package defpackage;

import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ba3 extends z93 {
    public static final ba3 e = new ba3(0, new Object[0]);
    public final transient Object[] c;
    public final transient int d;

    public ba3(int i, Object[] objArr) {
        this.c = objArr;
        this.d = i;
    }

    @Override // defpackage.q93
    public final Object[] d() {
        return this.c;
    }

    @Override // defpackage.q93
    public final int f() {
        return this.d;
    }

    @Override // defpackage.q93
    public final boolean g() {
        return false;
    }

    @Override // java.util.List
    public final Object get(int i) {
        ah2.G(i, this.d);
        Object obj = this.c[i];
        Objects.requireNonNull(obj);
        return obj;
    }

    @Override // defpackage.z93, defpackage.q93
    public final int h(Object[] objArr) {
        Object[] objArr2 = this.c;
        int i = this.d;
        System.arraycopy(objArr2, 0, objArr, 0, i);
        return i;
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public final int size() {
        return this.d;
    }
}
