using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public enum MemoryGameState { Idle, Countdown, RevealAll, Guessing, RoundWin, GameWin}



public class MemoryGameManager : MonoBehaviour
{

    [Header("Config & Grid")]
    public MemoryGameConfig config;
    public MemoryGameTile[] tiles;      // 12 entries (4x3)
    public MeshRenderer displayRenderer;//central display tile renderer

    [Header("UI")]
    public TextMeshProUGUI countdownLabel;  //10s pre-game & round reset countdwon (optional)

    [Header("Win Display")]
    public Material successDisplayMaterial; //assign a green/check material here

    [Header("Reward / Finish (optional)")]
    public GameObject rewardToReveal;
    public GameObject coverToHide;
    public DoorSwing door;

    [Header("SFX/VFX (optional)")]
    public AudioSource audioSource;
    public AudioClip sfxCorrect;
    public AudioClip sfxWrong;
    public AudioClip sfxRoundWin;
    public AudioClip sfxGameWin;

    public bool CanStart => _state == MemoryGameState.Idle;

    MemoryGameState _state = MemoryGameState.Idle;
    int _roundIndex = -1;       //-1 before first round
    int _targetAppearance = -1; //index 0..5 for the current target
    int _remainingThisRound = 0;//how many of the target remain to find

    readonly System.Random _rng = new System.Random();

    void Awake()
    {
        foreach (var t in tiles)
            if (t) t.OnStomped += OnTileStomped;

        SetCover(true);
        UpdateDisplay(null);
        ShowAllDefault();
    }

    void OnDestroy()
    {
        foreach (var t in tiles)
            if (t) t.OnStomped -= OnTileStomped;
    }

    public void BeginFromRope()
    {
        if (!CanStart) return;
        StartCoroutine(GameLoop());
    }

    IEnumerator GameLoop()
    {
        _state = MemoryGameState.Countdown;

        _roundIndex = 0;
        PreAssignRound(_roundIndex);

        yield return PreGameCountdown();

        for(_roundIndex = 0; _roundIndex < config.targetsPerRound.Length;)
        {
            bool preassigned = (_roundIndex == 0);

            yield return RunOneRound(_roundIndex, preassigned);

            if(_state == MemoryGameState.RoundWin)
            {
                _roundIndex++;
            }else if (_state == MemoryGameState.GameWin)
            {
                yield break;
            }
            //else(wrong) handled inside RunROneRound by restarting
        }

        //All rounds cleared
        _state = MemoryGameState.GameWin;
        HandleGameWin();
    }

    IEnumerator PreGameCountdown()
    {
        int secs = Mathf.Max(1, config.preGameCountdown);
        for(int t = secs; t > 0; t--)
        {
            SetCountdown($"Starting in {t}...");
            yield return new WaitForSeconds(1f);
        }
        SetCountdown("");
    }

    IEnumerator RunOneRound(int roundIndex, bool preassigned = false, bool keepTarget = false)
    {
        //Re-enable all tile colliders for a fresh round
        SetAllTileColliders(true);

        if (!preassigned)
        {
            int targetCount = config.targetsPerRound[roundIndex];
            AssignAppearances(targetCount, keepExistingTarget: keepTarget);
            PickAndDisplayTarget();
            ShowAllDefault();   //ensure hidden before reveal
        }
        
        //1 Assign appearances randomly, with a chosen target that appears N times this round
        //int targetCount = config.targetsPerRound[roundIndex];
        //AssignAppearances(targetCount);

        //2 Show All hidden appearances for revealSeconds
        _state = MemoryGameState.RevealAll;
        ShowAllHidden();
        yield return new WaitForSeconds(config.revealSeconds);

        //Hide grid, choose/display the Target appearance
        ShowAllDefault();
        //PickAndDisplayTarget();

        //4 Guessing Phase
        _state = MemoryGameState.Guessing;
        _remainingThisRound = config.targetsPerRound[roundIndex];

        //Wait here until the round ends(either success sets state RoundWIn, or a wrong guess restarts round)
        while (_state == MemoryGameState.Guessing)
            yield return null;

        if(_state == MemoryGameState.RoundWin)
        {
            //brief celebration
            if (audioSource && sfxRoundWin) audioSource.PlayOneShot(sfxRoundWin);
            yield return new WaitForSeconds(0.75f);
        }
        //else if (_state == MemoryGameState.Idle)
        //{
        //    //wrong -> round restarted internally after short feedback
        //    yield return null;
        //}
    }

    void AssignAppearances(int targetCount, bool keepExistingTarget = false)
    {
        //Build a bag of 12 entries with exactly targetCount copies of a randomly chosen appearance.
        int tileCount = config.TileCount;
        if(tiles == null || tiles.Length != tileCount)
        {
            Debug.LogError("[MemoryGame] Tile array length must match rows * cols");
            return;
        }


        if (!keepExistingTarget || _targetAppearance < 0)
            _targetAppearance = _rng.Next(0, Mathf.Max(1, config.appearanceMaterials.Length));
        //Choose target appearance 0..5
        //_targetAppearance = _rng.Next(0, Mathf.Max(1, config.appearanceMaterials.Length));

        //Prepare list of indices 0..11 and shuffle for target placements
        List<int> slots = new List<int>(tileCount);
        for (int i = 0; i < tileCount; i++) slots.Add(i);
        Shuffle(slots);

        //Assign target to first N
        for (int i = 0; i < tileCount; i++)
        {
            int idx = slots[i];
            if (i < targetCount) tiles[idx].SetHiddenIndex(_targetAppearance);
            else tiles[idx].SetHiddenIndex(RandomOtherAppearance(_targetAppearance));
        }
    }

    void PickAndDisplayTarget()
    {
        //Use the target chosen in AssignAppearances
        UpdateDisplay(config.appearanceMaterials[_targetAppearance]);
    }

    void ShowAllHidden()
    {
        foreach (var t in tiles) t.ShowHiddenAppearance();
    }

    void ShowAllDefault()
    {
        foreach (var t in tiles) t.ShowDefault();
    }

    void UpdateDisplay(Material m)
    {
        if (!displayRenderer) return;
        if(m == null)
        {
            displayRenderer.enabled = false;
        }
        else
        {
            displayRenderer.enabled = true;
            displayRenderer.sharedMaterial = m;
        }
    }

    void SetCountdown(string s)
    {
        if (countdownLabel) countdownLabel.text = s;
    }

    void OnTileStomped(MemoryGameTile tile)
    {
        if (_state != MemoryGameState.Guessing || !tile) return;

        bool correct = (tile.hiddenIndex == _targetAppearance);
        if (correct)
        {
            tile.ShowHiddenAppearance();

            //Prevent double hits on the smae tile
            var col = tile.GetComponent<Collider>();
            if (col) col.enabled = false;


            _remainingThisRound--;
            if (audioSource && sfxCorrect) audioSource.PlayOneShot(sfxCorrect);

            if (_remainingThisRound <= 0)
            {
                _state = (_roundIndex + 1 >= config.targetsPerRound.Length) ? MemoryGameState.GameWin : MemoryGameState.RoundWin;
                if (_state == MemoryGameState.GameWin) HandleGameWin();
            }
        }
        else
        {
            //wrong -> feedback and restart same round with fresh shuffle
            if (audioSource && sfxWrong) audioSource.PlayOneShot(sfxWrong);
            StartCoroutine(RestartCurrentRoundAfter(0.75f));
        }
    }

    IEnumerator RestartCurrentRoundAfter(float seconds)
    {
        _state = MemoryGameState.Idle; // pause input
        yield return new WaitForSeconds(seconds);

        //Hide grid, clear display, then re-run the same round
        ShowAllDefault();
        //UpdateDisplay(null);

        //Not necessary since RunOneRound does this but could be a safety check 
        SetAllTileColliders(true);
        StartCoroutine(RunOneRound(_roundIndex, preassigned: false, keepTarget: true));
    }

    void HandleGameWin()
    {
        ShowWinBoardAndDisplay();
        
        if (audioSource && sfxGameWin) audioSource.PlayOneShot(sfxGameWin);
        SetCover(false);
        if (door && !door.IsOpen) door.Open();
        if (rewardToReveal) rewardToReveal.SetActive(true);
        //TODO: trigger cutscene if desired
    }

    void SetCover(bool showCover)
    {
        if (coverToHide) coverToHide.SetActive(showCover);
        if (rewardToReveal) rewardToReveal.SetActive(!showCover);
    }

    int RandomOtherAppearance(int except)
    {
        int n = Mathf.Max(1, config.appearanceMaterials.Length);
        int v = _rng.Next(0, n - 1);
        return (v >= except) ? v + 1 : v; //simple pick excluding 'except'
    }

    void Shuffle<T>(IList<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = _rng.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    void SetAllTileColliders(bool enabled)
    {
        if (tiles == null) return;
        foreach(var t in tiles)
        {
            if (!t) continue;
            var col = t.GetComponent<Collider>();
            if (col) col.enabled = enabled;
        }
    }

    void PreAssignRound(int roundIndex)
    {
        //1 Build the grid mapping and choose the target
        int targetCount = config.targetsPerRound[roundIndex];
        AssignAppearances(targetCount);     //sets _targetAppearance internally

        //2 Show the target on the display immediately (keeps showing through countdown and reveal)
        PickAndDisplayTarget();

        //3 Make sure tiles are hidden while we preview the target
        ShowAllDefault();
    }


    void ShowWinBoardAndDisplay()
    {
        //1 Arrange the grid as 6 left right paris across rows
        //For rows 3 cols 4 pairs (0,z) (2,3) on each row
        //Repeating with appearance indices 0..5
        int rows = config.rows;
        int cols = config.cols;
        int total = tiles.Length;
        int appearances = Mathf.Max(1, config.appearanceMaterials.Length);

        int pairIdx = 0;
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c+= 2)
            {
                int a = pairIdx % appearances; // cycles 0 -5
                int i0 = r * cols + c;
                int i1 = i0 + 1;
                if(i0 >= 0 && i0 < total && tiles[i0]) tiles[i0].SetHiddenIndex(a);
                if(i1 >= 0 && i1 < total && tiles[i1]) tiles[i1].SetHiddenIndex(a);
                pairIdx++;

            }
        }

        //Reveal all hidden appearances (pairs are visible
        ShowAllHidden();

        //Disable colliders so player cant interact anymore
        SetAllTileColliders(false);

        //FLip the display to a success material (check or green)
        if (successDisplayMaterial)
            UpdateDisplay(successDisplayMaterial);
    }


}
