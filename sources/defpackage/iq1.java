package defpackage;

import java.util.LinkedHashMap;
import java.util.Map;
import kotlinx.coroutines.flow.MutableStateFlow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class iq1 {
    public final LinkedHashMap a;
    public final LinkedHashMap b;
    public final LinkedHashMap c;
    public final LinkedHashMap d;
    public final vp e;

    public iq1(Map map) {
        map.getClass();
        this.a = new LinkedHashMap(map);
        this.b = new LinkedHashMap();
        this.c = new LinkedHashMap();
        this.d = new LinkedHashMap();
        this.e = new vp(this, (byte) 4);
    }

    public final MutableStateFlow a(String str, Object obj) {
        LinkedHashMap linkedHashMap = this.d;
        Object objA = linkedHashMap.get(str);
        if (objA == null) {
            LinkedHashMap linkedHashMap2 = this.a;
            if (!linkedHashMap2.containsKey(str)) {
                linkedHashMap2.put(str, obj);
            }
            objA = ia3.a(linkedHashMap2.get(str));
            linkedHashMap.put(str, objA);
        }
        return (MutableStateFlow) objA;
    }

    public final void b(String str, Object obj) {
        str.getClass();
        this.a.put(str, obj);
        MutableStateFlow mutableStateFlow = (MutableStateFlow) this.c.get(str);
        if (mutableStateFlow != null) {
            mutableStateFlow.setValue(obj);
        }
        MutableStateFlow mutableStateFlow2 = (MutableStateFlow) this.d.get(str);
        if (mutableStateFlow2 != null) {
            mutableStateFlow2.setValue(obj);
        }
    }
}
