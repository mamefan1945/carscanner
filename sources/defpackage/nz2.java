package defpackage;

import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class nz2 extends hx2 {
    public static final nz2 e = new nz2(0, new Object[0]);
    public final transient Object[] c;
    public final transient int d;

    public nz2(int i, Object[] objArr) {
        this.c = objArr;
        this.d = i;
    }

    @Override // defpackage.hx2, defpackage.zv2
    public final int d(Object[] objArr) {
        Object[] objArr2 = this.c;
        int i = this.d;
        System.arraycopy(objArr2, 0, objArr, 0, i);
        return i;
    }

    @Override // defpackage.zv2
    public final int e() {
        return this.d;
    }

    @Override // defpackage.zv2
    public final int f() {
        return 0;
    }

    @Override // java.util.List
    public final Object get(int i) {
        wm3.n(i, this.d);
        Object obj = this.c[i];
        Objects.requireNonNull(obj);
        return obj;
    }

    @Override // defpackage.zv2
    public final boolean h() {
        return false;
    }

    @Override // defpackage.zv2
    public final Object[] i() {
        return this.c;
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public final int size() {
        return this.d;
    }
}
