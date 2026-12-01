package androidx.recyclerview.widget;

import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class u implements Runnable {
    public final /* synthetic */ t a;
    public final /* synthetic */ int b;
    public final /* synthetic */ ItemTouchHelper c;

    public u(ItemTouchHelper itemTouchHelper, t tVar, int i) {
        this.c = itemTouchHelper;
        this.a = tVar;
        this.b = i;
    }

    @Override // java.lang.Runnable
    public final void run() {
        t tVar = this.a;
        RecyclerView.ViewHolder viewHolder = tVar.e;
        ItemTouchHelper itemTouchHelper = this.c;
        RecyclerView recyclerView = itemTouchHelper.r;
        if (recyclerView == null || !recyclerView.isAttachedToWindow() || tVar.k || viewHolder.getAbsoluteAdapterPosition() == -1) {
            return;
        }
        RecyclerView.ItemAnimator itemAnimator = itemTouchHelper.r.getItemAnimator();
        if (itemAnimator == null || !itemAnimator.isRunning(null)) {
            ArrayList arrayList = itemTouchHelper.p;
            int size = arrayList.size();
            for (int i = 0; i < size; i++) {
                if (((z) arrayList.get(i)).l) {
                }
            }
            itemTouchHelper.m.onSwiped(viewHolder, this.b);
            return;
        }
        itemTouchHelper.r.post(this);
    }
}
