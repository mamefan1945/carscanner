package androidx.recyclerview.widget;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class m extends RecyclerView.OnScrollListener {
    public final /* synthetic */ n a;

    public m(n nVar) {
        this.a = nVar;
    }

    @Override // androidx.recyclerview.widget.RecyclerView.OnScrollListener
    public final void onScrolled(RecyclerView recyclerView, int i, int i2) {
        int iComputeHorizontalScrollOffset = recyclerView.computeHorizontalScrollOffset();
        int iComputeVerticalScrollOffset = recyclerView.computeVerticalScrollOffset();
        n nVar = this.a;
        int i3 = nVar.a;
        int iComputeVerticalScrollRange = nVar.s.computeVerticalScrollRange();
        int i4 = nVar.r;
        nVar.t = iComputeVerticalScrollRange - i4 > 0 && i4 >= i3;
        int iComputeHorizontalScrollRange = nVar.s.computeHorizontalScrollRange();
        int i5 = nVar.q;
        boolean z = iComputeHorizontalScrollRange - i5 > 0 && i5 >= i3;
        nVar.u = z;
        boolean z2 = nVar.t;
        if (!z2 && !z) {
            if (nVar.v != 0) {
                nVar.d(0);
                return;
            }
            return;
        }
        if (z2) {
            float f = i4;
            nVar.l = (int) ((((f / 2.0f) + iComputeVerticalScrollOffset) * f) / iComputeVerticalScrollRange);
            nVar.k = Math.min(i4, (i4 * i4) / iComputeVerticalScrollRange);
        }
        if (nVar.u) {
            float f2 = iComputeHorizontalScrollOffset;
            float f3 = i5;
            nVar.o = (int) ((((f3 / 2.0f) + f2) * f3) / iComputeHorizontalScrollRange);
            nVar.n = Math.min(i5, (i5 * i5) / iComputeHorizontalScrollRange);
        }
        byte b = nVar.v;
        if (b == 0 || b == 1) {
            nVar.d(1);
        }
    }
}
