using System.Collections;
using UnityEngine;

public class BaitSelectUI : ItemDataButtonGenerator
{
    public override UIType ButtonType { get => UIType.LevelBaitSelect; set => throw new System.NotImplementedException(); }

    public void Start()
    {
        //AudioManager.Instance.OnVoiceLineOver -= SkipBaitSelection;
        //AudioManager.Instance.OnVoiceLineOver += SkipBaitSelection;
        AudioManager.Instance.OnVoiceLineChainOver += ClickLastBait;
        GameManager.Instance.InputController.OnSkip += ClickLastBait;
    }
    public void OnDestroy()
    {
        //AudioManager.Instance.OnVoiceLineOver -= SkipBaitSelection;
        AudioManager.Instance.OnVoiceLineChainOver -= ClickLastBait;
        GameManager.Instance.InputController.OnSkip -= ClickLastBait;
    }

    #region Public Methods

    public void EnableBaitUI(bool enable)
    {
        this.gameObject.SetActive(enable);
        EnableUI(enable);
        return;
    }

    //A method that plays the right hover sound for the current bait
    public void BaitHovered(int baitIndex)
    {
        BaitDatas.BaitData data = (BaitDatas.BaitData)this.Items[baitIndex].OwnedItemData;
        AudioManager.Instance.StopBaitSound();
        AudioManager.Instance.PlayBaitSound(data.BaitSelectAudio);
    }

    public void BaitClicked(int baitIndex)
    {
        if (!base.AllowUIPress(ButtonType))
        {
            //allow overriding
            return;
        }
        AudioManager.Instance.StopBaitSound();
        AudioManager.Instance.PlayOneShot(FMODManager.Instance.AttatchBaitSounds[baitIndex]);
        InventoryManager.Instance.CurrentBait = InventoryManager.Instance.BaitDatas.Datas[baitIndex];
        InventoryManager.Instance.OwnedBaitTypeDatas[baitIndex].quantity--;
        EnableBaitUI(false);
    }

    #endregion


    #region Private Methods

    private void EnableUI(bool enable)
    {
        if (enable == false)
        {
            GameManager.Instance.LevelController.SetState(LevelController.State.IdleWithBait);
            GameManager.Instance.EventSystem.SetSelectedGameObject(null);
        }
        else
        {
            AudioManager.Instance.StopBaitSound();
            AudioManager.Instance.PlayOneShot(FMODManager.Instance.BaitBoxOpen);
        }
    }

    private void ClickLastBait()
    {
        if(GameManager.Instance.LevelController.CurrentState == LevelController.State.AttatchBait &&
            InventoryManager.Instance.OneBaitTypeLeft)
        {
            for (int i = 0; i < InventoryManager.Instance.OwnedBaitTypeDatas.Count; i++)
            {
                if (InventoryManager.Instance.OwnedBaitTypeDatas[i].quantity > 0)
                {
                    BaitClicked(i);
                }
            }
        }
    }

    #endregion
}