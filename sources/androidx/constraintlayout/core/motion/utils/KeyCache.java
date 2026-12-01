package androidx.constraintlayout.core.motion.utils;

import java.util.Arrays;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class KeyCache {
    public final HashMap a = new HashMap();

    public float getFloatValue(Object obj, String str, int i) {
        HashMap map;
        float[] fArr;
        HashMap map2 = this.a;
        if (map2.containsKey(obj) && (map = (HashMap) map2.get(obj)) != null && map.containsKey(str) && (fArr = (float[]) map.get(str)) != null && fArr.length > i) {
            return fArr[i];
        }
        return Float.NaN;
    }

    public void setFloatValue(Object obj, String str, int i, float f) {
        HashMap map = this.a;
        if (!map.containsKey(obj)) {
            HashMap map2 = new HashMap();
            float[] fArr = new float[i + 1];
            fArr[i] = f;
            map2.put(str, fArr);
            map.put(obj, map2);
            return;
        }
        HashMap map3 = (HashMap) map.get(obj);
        if (map3 == null) {
            map3 = new HashMap();
        }
        if (!map3.containsKey(str)) {
            float[] fArr2 = new float[i + 1];
            fArr2[i] = f;
            map3.put(str, fArr2);
            map.put(obj, map3);
            return;
        }
        float[] fArrCopyOf = (float[]) map3.get(str);
        if (fArrCopyOf == null) {
            fArrCopyOf = new float[0];
        }
        if (fArrCopyOf.length <= i) {
            fArrCopyOf = Arrays.copyOf(fArrCopyOf, i + 1);
        }
        fArrCopyOf[i] = f;
        map3.put(str, fArrCopyOf);
    }
}
