using System.Collections;
using UnityEngine;

public class BaitSelectUI : ItemDataButtonGenerator
{
    public override UIType ButtonType { get => UIType.LevelBaitSelect; set => throw new System.NotImplementedException(); }

    public void Start()
    {
        AudioManager.Instance.OnVoiceLineOver -= SkipBaitSelection;
        AudioManager.Instance.OnVoiceLineOver += SkipBaitSelection;
    }
    public void OnDestroy()
    {
        AudioManager.Instance.OnVoiceLineOver -= SkipBaitSelection;
    }

    #region Public Methods

    public void EnableBaitUI(bool enable)
    {
        this.gameObject.SetActive(enable);
        //StartCoroutine(EnableUI(enable));
        EnableUI(enable);
        return;
    }

    public void BaitSelected(int baitIndex)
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
            if (InventoryManager.Instance.OneBaitTypeLeft)
            {
                ClickLastBait();
            }
            else
            {
                //this.gameObject.SetActive(enable);

                AudioManager.Instance.StopBaitSound();
                AudioManager.Instance.PlayOneShot(FMODManager.Instance.BaitBoxOpen);
                //WaitToOpenBaitBox();
            }
        }
    }

    private void ClickLastBait()
    {
        for (int i = 0; i < InventoryManager.Instance.OwnedBaitTypeDatas.Count; i++)
        {
            if (InventoryManager.Instance.OwnedBaitTypeDatas[i].quantity > 0)
            {
                BaitClicked(i);
            }
        }
    }

    private void SkipBaitSelection(bool value)
    {
        if (!this.gameObject.activeSelf)
        {
            return;
        }
        if (GameManager.Instance.LevelController.CurrentState != LevelController.State.AttatchBait)
        {
            return;
        }
        if (InventoryManager.Instance.OneBaitTypeLeft)
        {
            ClickLastBait();
        }
    }

    private IEnumerator SelectButtonAfterOneFrame(GameObject button)
    {
        yield return new WaitForEndOfFrame();
        GameManager.Instance.InputController.SelectButton(button);
    }

    private void WaitToOpenBaitBox()
    {
        //BaitDatas.BaitData data = (BaitDatas.BaitData)this.Items[baitIndex].OwnedItemData;
        //AudioManager.Instance.PlayBaitSound(true, this.BaitIndex);
    }

    #endregion
}