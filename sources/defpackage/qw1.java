package defpackage;

import androidx.collection.SparseArrayCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class qw1 extends yl0 {
    public int a;
    public final /* synthetic */ SparseArrayCompat b;

    public qw1(SparseArrayCompat sparseArrayCompat) {
        this.b = sparseArrayCompat;
    }

    @Override // java.util.Iterator
    public final boolean hasNext() {
        return this.a < this.b.size();
    }

    @Override // defpackage.yl0
    public final int nextInt() {
        int i = this.a;
        this.a = i + 1;
        return this.b.keyAt(i);
    }
}
