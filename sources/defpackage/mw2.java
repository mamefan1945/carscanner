package defpackage;

import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class mw2 extends vu2 {
    public static final mw2 h = new mw2(0, new Object[0]);
    public final transient Object[] f;
    public final transient int g;

    public mw2(int i, Object[] objArr) {
        super((byte) 1);
        this.f = objArr;
        this.g = i;
    }

    @Override // defpackage.vu2, defpackage.em2
    public final int d(Object[] objArr) {
        Object[] objArr2 = this.f;
        int i = this.g;
        System.arraycopy(objArr2, 0, objArr, 0, i);
        return i;
    }

    @Override // defpackage.em2
    public final int e() {
        return this.g;
    }

    @Override // defpackage.em2
    public final int g() {
        return 0;
    }

    @Override // java.util.List
    public final Object get(int i) {
        vo.s(i, this.g);
        Object obj = this.f[i];
        Objects.requireNonNull(obj);
        return obj;
    }

    @Override // defpackage.em2
    public final Object[] i() {
        return this.f;
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public final int size() {
        return this.g;
    }
}
