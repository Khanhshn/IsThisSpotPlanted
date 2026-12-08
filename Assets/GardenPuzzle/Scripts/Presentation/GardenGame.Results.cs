using GardenPuzzle.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace GardenPuzzle.Presentation
{
    public sealed partial class GardenGame
    {
        private string ScoreKey(int index)=>SaveKey+"Score."+catalog.levels[index].id;
        private string ScoreTotalKey(int index)=>SaveKey+"ScoreTotal."+catalog.levels[index].id;
        private int BestScore(int index)
        {
            int total=catalog.levels[index].RequirementCount;
            // Before ratings existed, passing a V2 level required a perfect solution.
            if(!PlayerPrefs.HasKey(ScoreKey(index)))return index<completedLevels?total:0;
            // These two V2 puzzles lost a duplicate nutrition objective in the November 18 update.
            string id=catalog.levels[index].id;
            int previousTotal=PlayerPrefs.GetInt(ScoreTotalKey(index),id=="mia-09"?14:id=="mia-10"?19:total);
            return GardenState.RebaseScore(PlayerPrefs.GetInt(ScoreKey(index)),previousTotal,total);
        }

        private void ShowLevelResult()
        {
            CancelDrag();modalOpen=true;
            var overlay=Box("result-overlay");overlay.name="level-result";root.Add(overlay);
            overlay.Add(Box("result-wash"));
            var stage=Box("result-stage");overlay.Add(stage);
            overlay.RegisterCallback<GeometryChangedEvent>(_=>FitGardenStage(overlay,stage));FitGardenStage(overlay,stage);
            bool perfect=state.Rating==LevelRating.Gold;stage.EnableInClassList("perfect",perfect);
            var star=new GardenRatingArt(state.Rating,true);star.AddToClassList("result-star");stage.Add(star);
            var score=Box("result-score");stage.Add(score);
            var fill=Box("result-score-fill");fill.style.width=Length.Percent(100f*state.SatisfiedRequirements/state.TotalRequirements);score.Add(fill);
            score.Add(Text(state.SatisfiedRequirements+" / "+state.TotalRequirements,"result-score-count"));
            var leaf=new Image{image=Resources.Load<Texture2D>("Garden/Art/ProgressStickers-v1"),uv=new Rect(0,0,.5f,1),scaleMode=ScaleMode.ScaleToFit,pickingMode=PickingMode.Ignore};
            leaf.AddToClassList("result-score-sticker");score.Add(leaf);
            string title=perfect?"Hoàn hảo!":"Đã hoàn thành!";
            stage.Add(Text(title,"result-title-shadow"));stage.Add(Text(title,"result-title"));
            stage.Add(Text(perfect?"SAO VÀNG":"SAO BẠC","result-rating"));
            var actions=Box("result-actions");stage.Add(actions);
            int chapter=catalog.ChapterIndex(levelIndex);var chapterLevels=catalog.ChapterLevels(state.Level.chapterId);
            bool last=levelIndex==chapterLevels[chapterLevels.Count-1];
            bool nextChapter=last&&chapter+1<catalog.chapters.Length;
            System.Action<int> map=index=>{modalOpen=false;Refresh();OpenChapterMap(index);};
            var next=PaperButton(nextChapter?"Sang chương "+(chapter+2):last?"Xem bản đồ":"Sang màn",
                ()=>{if(last)map(nextChapter?chapter+1:chapter);else LoadLevel(levelIndex+1);},"result-next");
            next.AddToClassList("mint");actions.Add(next);
            actions.Add(PaperButton("Chơi lại",()=>LoadLevel(levelIndex),"result-retry"));
            if(!last||nextChapter)actions.Add(PaperButton("Bản đồ",()=>map(chapter),"result-map"));
            next.Focus();
        }

    }
}
