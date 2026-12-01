package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class vm2 extends in2 {
    public final transient in2 f;

    public vm2(in2 in2Var) {
        super((byte) 0);
        this.f = in2Var;
    }

    @Override // defpackage.in2, java.util.AbstractCollection, java.util.Collection, java.util.List
    public final boolean contains(Object obj) {
        return this.f.contains(obj);
    }

    @Override // java.util.List
    public final Object get(int i) {
        in2 in2Var = this.f;
        vo.u(i, in2Var.size());
        return in2Var.get((in2Var.size() - 1) - i);
    }

    @Override // defpackage.in2, java.util.List
    public final int indexOf(Object obj) {
        in2 in2Var = this.f;
        int iLastIndexOf = in2Var.lastIndexOf(obj);
        if (iLastIndexOf >= 0) {
            return (in2Var.size() - 1) - iLastIndexOf;
        }
        return -1;
    }

    @Override // defpackage.in2
    public final in2 k() {
        return this.f;
    }

    @Override // defpackage.in2, java.util.List
    /* JADX INFO: renamed from: l */
    public final in2 subList(int i, int i2) {
        in2 in2Var = this.f;
        vo.x(i, i2, in2Var.size());
        return in2Var.subList(in2Var.size() - i2, in2Var.size() - i).k();
    }

    @Override // defpackage.in2, java.util.List
    public final int lastIndexOf(Object obj) {
        in2 in2Var = this.f;
        int iIndexOf = in2Var.indexOf(obj);
        if (iIndexOf >= 0) {
            return (in2Var.size() - 1) - iIndexOf;
        }
        return -1;
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public final int size() {
        return this.f.size();
    }
}
