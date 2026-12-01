package androidx.arch.core.internal;

import java.util.HashMap;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class FastSafeIterableMap<K, V> extends SafeIterableMap<K, V> {
    public final HashMap e = new HashMap();

    public Map.Entry<K, V> ceil(K k) {
        if (contains(k)) {
            return ((SafeIterableMap.Entry) this.e.get(k)).d;
        }
        return null;
    }

    public boolean contains(K k) {
        return this.e.containsKey(k);
    }

    @Override // androidx.arch.core.internal.SafeIterableMap
    public final SafeIterableMap.Entry get(Object obj) {
        return (SafeIterableMap.Entry) this.e.get(obj);
    }

    @Override // androidx.arch.core.internal.SafeIterableMap
    public final Object putIfAbsent(Object obj, Object obj2) {
        SafeIterableMap.Entry entry = get(obj);
        if (entry != null) {
            return entry.b;
        }
        SafeIterableMap.Entry entry2 = new SafeIterableMap.Entry(obj, obj2);
        this.d++;
        SafeIterableMap.Entry entry3 = this.b;
        if (entry3 == null) {
            this.a = entry2;
            this.b = entry2;
        } else {
            entry3.c = entry2;
            entry2.d = entry3;
            this.b = entry2;
        }
        this.e.put(obj, entry2);
        return null;
    }

    /* JADX WARN: Multi-variable type inference failed */
    @Override // androidx.arch.core.internal.SafeIterableMap
    public final Object remove(Object obj) {
        Object objRemove = super.remove(obj);
        this.e.remove(obj);
        return objRemove;
    }
}
