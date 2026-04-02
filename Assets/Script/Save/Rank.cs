using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Rank : MonoBehaviour
{
    public static String PATH = Application.dataPath + "/rank.json";    // 파일 저장 위치
    public static int MAX_LEN = 5;                                      // 랭크 최대 갯수

    public static void Exists()
    {
        if (!File.Exists(PATH)) File.WriteAllText(PATH, JsonUtility.ToJson(new RankDataList()));
    }

    public static void Init()
    {
        File.WriteAllText(PATH, JsonUtility.ToJson(new RankDataList()));
    }

    public static List<RankData> Load()
    {                                       // 데이터를 불러오는 함수
        return JsonUtility.FromJson<RankDataList>(File.ReadAllText(PATH)).data; // JsonUtility를 활용한 파일 불러오기(File.ReadAllText에서 string 불러옴)
    }

    public static void Add(RankData data)
    {                                             // 랭크 데이터 추가
        List<RankData> datas = Load();                                                  // 랭크 데이터 불러오기
        datas.Add(data);                                                                // 랭크 리스트에 데이터 추가
        datas.Sort((x, y) => x.score.CompareTo(y.score));     // 랭크 리스트를 점수를 기준으로 정렬  
        if (datas.Count > MAX_LEN)                                                      // 랭크 리스트가 최대 갯수보다 많으면 마지막 요소 삭제
            datas.RemoveAt(MAX_LEN);
        File.WriteAllText(PATH, JsonUtility.ToJson(new RankDataList(datas)));   // 랭크 데이터를 디스크에 저장
    }

    public static void Add(String name, int score) => Add(new RankData(name, score));   // 랭크 데이터를 이름과 점수로 저장

    [Serializable]
    public class RankData
    {                         // 랭크 정보 저장용 클래스
        public String name;                         // 세부적 내용 추가 가능하지만 name과 score는 필수
        public int score;

        public RankData(String name, int score)
        {   // 추가 요소가 있을 시 아래에 this.{추가 요소} = {추가 요소};를 추가해야함
            this.name = name;
            this.score = score;
        }
    }

    // 변경하면 안됨.
    [Serializable]
    private class RankDataList
    {
        public List<RankData> data;

        public RankDataList(List<RankData> data)
        {
            this.data = data;
        }

        public RankDataList()
        {
            this.data = new();
        }
    }
}
