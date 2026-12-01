package androidx.lifecycle.viewmodel;

import java.util.LinkedHashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c extends CreationExtras {
    public c(CreationExtras creationExtras) {
        creationExtras.getClass();
        LinkedHashMap linkedHashMap = creationExtras.a;
        linkedHashMap.getClass();
        this.a.putAll(linkedHashMap);
    }

    public final void a(CreationExtras.Key key, Object obj) {
        key.getClass();
        this.a.put(key, obj);
    }

    @Override // androidx.lifecycle.viewmodel.CreationExtras
    public final Object get(CreationExtras.Key key) {
        key.getClass();
        return this.a.get(key);
    }

    public /* synthetic */ c(int i) {
        this(b.INSTANCE);
    }
}
