package defpackage;

import java.util.Iterator;
import java.util.List;
import java.util.ListIterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class am1 extends y {
    public final List a;

    public am1(List list) {
        this.a = list;
    }

    @Override // defpackage.j
    public final int d() {
        return this.a.size();
    }

    @Override // java.util.List
    public final Object get(int i) {
        if (i >= 0 && i <= size() - 1) {
            return this.a.get((size() - 1) - i);
        }
        StringBuilder sbT = b2.t(i, "Element index ", " must be in range [");
        sbT.append(new dm0(0, size() - 1, 1));
        sbT.append("].");
        throw new IndexOutOfBoundsException(sbT.toString());
    }

    @Override // defpackage.y, java.util.Collection, java.lang.Iterable, java.util.List
    public final Iterator iterator() {
        return new zl1(this, 0);
    }

    @Override // defpackage.y, java.util.List
    public final ListIterator listIterator() {
        return new zl1(this, 0);
    }

    @Override // defpackage.y, java.util.List
    public final ListIterator listIterator(int i) {
        return new zl1(this, i);
    }
}
