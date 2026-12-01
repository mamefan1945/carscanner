package defpackage;

import java.util.ArrayList;
import java.util.Collections;
import java.util.LinkedHashMap;
import java.util.Map;
import java.util.NoSuchElementException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class wv0 extends px2 {
    public static Object A(Map map, Object obj) {
        map.getClass();
        Object obj2 = map.get(obj);
        if (obj2 != null || map.containsKey(obj)) {
            return obj2;
        }
        throw new NoSuchElementException("Key " + obj + " is missing in the map.");
    }

    public static int B(int i) {
        if (i < 0) {
            return i;
        }
        if (i < 3) {
            return i + 1;
        }
        if (i < 1073741824) {
            return (int) ((i / 0.75f) + 1.0f);
        }
        return Integer.MAX_VALUE;
    }

    public static void C(Map map, ArrayList arrayList) {
        map.getClass();
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            z91 z91Var = (z91) obj;
            map.put(z91Var.a, z91Var.b);
        }
    }

    public static Map D(ArrayList arrayList) {
        int size = arrayList.size();
        if (size == 0) {
            z40 z40Var = z40.INSTANCE;
            z40Var.getClass();
            return z40Var;
        }
        if (size != 1) {
            LinkedHashMap linkedHashMap = new LinkedHashMap(B(arrayList.size()));
            C(linkedHashMap, arrayList);
            return linkedHashMap;
        }
        z91 z91Var = (z91) arrayList.get(0);
        z91Var.getClass();
        Map mapSingletonMap = Collections.singletonMap(z91Var.a, z91Var.b);
        mapSingletonMap.getClass();
        return mapSingletonMap;
    }

    public static Map E(LinkedHashMap linkedHashMap) {
        linkedHashMap.getClass();
        int size = linkedHashMap.size();
        if (size == 0) {
            z40 z40Var = z40.INSTANCE;
            z40Var.getClass();
            return z40Var;
        }
        if (size != 1) {
            return new LinkedHashMap(linkedHashMap);
        }
        Map.Entry entry = (Map.Entry) linkedHashMap.entrySet().iterator().next();
        Map mapSingletonMap = Collections.singletonMap(entry.getKey(), entry.getValue());
        mapSingletonMap.getClass();
        return mapSingletonMap;
    }
}
