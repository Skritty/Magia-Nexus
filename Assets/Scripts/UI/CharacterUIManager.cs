using System.Collections.Generic;
using Skritty.Tools.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CharacterUIManager : Singleton<CharacterUIManager>, IPointerDownHandler, IUpdatable
{
    public Entity selectedCharacter;
    public ViewableGameAssetUIItem defaultVGAUI;
    public RectTransform skills, conditions, reactions;
    public Sprite lineImage;
    public Vector2 graphScale;
    public float lineWidth;
    public List<Entity> partyMembers;
    public void OnPointerDown(PointerEventData eventData)
    {
        // Add character list/clicking on characters in the scene (character select)
    }

    public void UpdateUI()
    {
        UpdateSkillUI();
    }

    private void UpdateSkillUI()
    {
        foreach (Transform skillUI in skills)
        {
            if (skillUI.TryGetComponent(out ViewableGameAssetUIItem VGAUI))
            {
                VGAUI.ReleaseObject();
            }
        }
        foreach (Skill skill in selectedCharacter.GetStat<Stat_Skills>())
        {
            ViewableGameAssetUIItem VGAUI = defaultVGAUI.RequestObject<ViewableGameAssetUIItem>();
            VGAUI.transform.SetParent(skills, true);
            VGAUI.asset = skill;
            VGAUI.UpdateUI();
        }

        foreach (Transform conditionUI in conditions)
        {
            if (conditionUI.TryGetComponent(out ViewableGameAssetUIItem VGAUI))
            {
                VGAUI.ReleaseObject();
            }
        }
        foreach (SkillCondition condition in selectedCharacter.GetStat<Stat_SkillConditions>())
        {
            ViewableGameAssetUIItem VGAUI = defaultVGAUI.RequestObject<ViewableGameAssetUIItem>();
            VGAUI.transform.SetParent(conditions, true);
            VGAUI.asset = condition;
            VGAUI.UpdateUI();
        }

        foreach (Transform reactionUI in reactions)
        {
            if (reactionUI.TryGetComponent(out ViewableGameAssetUIItem VGAUI))
            {
                VGAUI.ReleaseObject();
            }
        }
        foreach (SkillCondition reaction in selectedCharacter.GetStat<Stat_SkillReactions>())
        {
            ViewableGameAssetUIItem VGAUI = defaultVGAUI.RequestObject<ViewableGameAssetUIItem>();
            VGAUI.transform.SetParent(reactions, true);
            VGAUI.asset = reaction;
            VGAUI.UpdateUI();
        }
    }

    public void SelectPartyMember(int number)
    {
        if (partyMembers.Count <= number) return;
        selectedCharacter = partyMembers[number];
        UpdateUI();
    }
}
