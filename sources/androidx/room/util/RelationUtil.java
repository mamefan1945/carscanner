package androidx.room.util;

import defpackage.ib;
import defpackage.tu0;
import defpackage.w82;
import java.util.HashMap;
import java.util.Iterator;
import java.util.LinkedHashMap;
import java.util.Map;
import kotlin.jvm.functions.Function1;

/* JADX INFO: loaded from: classes.dex */
public final class RelationUtil {
    public static final int MAX_BIND_PARAMETER_CNT = 999;

    public static final <K, V> void recursiveFetchArrayMap(ib ibVar, boolean z, Function1<? super ib, w82> function1) {
        ibVar.getClass();
        function1.getClass();
        ib ibVar2 = new ib(999);
        int i = ibVar.c;
        int i2 = 0;
        int i3 = 0;
        while (i2 < i) {
            if (z) {
                ibVar2.put(ibVar.f(i2), ibVar.h(i2));
            } else {
                ibVar2.put(ibVar.f(i2), null);
            }
            i2++;
            i3++;
            if (i3 == 999) {
                function1.invoke(ibVar2);
                if (!z) {
                    ibVar.putAll((Map<Object, Object>) ibVar2);
                }
                ibVar2.clear();
                i3 = 0;
            }
        }
        if (i3 > 0) {
            function1.invoke(ibVar2);
            if (z) {
                return;
            }
            ibVar.putAll((Map<Object, Object>) ibVar2);
        }
    }

    public static final <K, V> void recursiveFetchHashMap(HashMap<K, V> map, boolean z, Function1<? super HashMap<K, V>, w82> function1) {
        int i;
        map.getClass();
        function1.getClass();
        HashMap map2 = new HashMap(999);
        Iterator<K> it = map.keySet().iterator();
        loop0: while (true) {
            i = 0;
            do {
                if (!it.hasNext()) {
                    break loop0;
                }
                K next = it.next();
                next.getClass();
                if (z) {
                    map2.put(next, map.get(next));
                } else {
                    map2.put(next, null);
                }
                i++;
            } while (i != 999);
            function1.invoke(map2);
            if (!z) {
                map.putAll(map2);
            }
            map2.clear();
        }
        if (i > 0) {
            function1.invoke(map2);
            if (z) {
                return;
            }
            map.putAll(map2);
        }
    }

    public static final <V> void recursiveFetchLongSparseArray(tu0 tu0Var, boolean z, Function1<? super tu0, w82> function1) {
        tu0Var.getClass();
        function1.getClass();
        tu0 tu0Var2 = new tu0(999);
        int iJ = tu0Var.j();
        int i = 0;
        int i2 = 0;
        while (i < iJ) {
            if (z) {
                tu0Var2.h(tu0Var.g(i), tu0Var.k(i));
            } else {
                tu0Var2.h(tu0Var.g(i), null);
            }
            i++;
            i2++;
            if (i2 == 999) {
                function1.invoke(tu0Var2);
                if (!z) {
                    int iJ2 = tu0Var2.j();
                    for (int i3 = 0; i3 < iJ2; i3++) {
                        tu0Var.h(tu0Var2.g(i3), tu0Var2.k(i3));
                    }
                }
                tu0Var2.b();
                i2 = 0;
            }
        }
        if (i2 > 0) {
            function1.invoke(tu0Var2);
            if (z) {
                return;
            }
            int iJ3 = tu0Var2.j();
            for (int i4 = 0; i4 < iJ3; i4++) {
                tu0Var.h(tu0Var2.g(i4), tu0Var2.k(i4));
            }
        }
    }

    public static final <K, V> void recursiveFetchMap(Map<K, V> map, boolean z, Function1<? super Map<K, V>, w82> function1) {
        int i;
        map.getClass();
        function1.getClass();
        LinkedHashMap linkedHashMap = new LinkedHashMap();
        Iterator<K> it = map.keySet().iterator();
        loop0: while (true) {
            i = 0;
            do {
                if (!it.hasNext()) {
                    break loop0;
                }
                K next = it.next();
                if (z) {
                    linkedHashMap.put(next, map.get(next));
                } else {
                    linkedHashMap.put(next, null);
                }
                i++;
            } while (i != 999);
            function1.invoke(linkedHashMap);
            if (!z) {
                map.putAll(linkedHashMap);
            }
            linkedHashMap.clear();
        }
        if (i > 0) {
            function1.invoke(linkedHashMap);
            if (z) {
                return;
            }
            map.putAll(linkedHashMap);
        }
    }
}
