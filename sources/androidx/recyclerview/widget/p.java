package androidx.recyclerview.widget;

import android.os.Trace;
import defpackage.c42;
import defpackage.hu0;
import defpackage.my1;
import defpackage.rf0;
import defpackage.u6;
import java.util.ArrayList;
import java.util.Collections;
import java.util.concurrent.TimeUnit;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class p implements Runnable {
    public static final ThreadLocal e = new ThreadLocal();
    public static final u6 f = new u6((byte) 2);
    public long b;
    public long c;
    public final ArrayList a = new ArrayList();
    public final ArrayList d = new ArrayList();

    public static RecyclerView.ViewHolder c(RecyclerView recyclerView, int i, long j) {
        int iH = recyclerView.mChildHelper.h();
        for (int i2 = 0; i2 < iH; i2++) {
            RecyclerView.ViewHolder childViewHolderInt = RecyclerView.getChildViewHolderInt(recyclerView.mChildHelper.g(i2));
            if (childViewHolderInt.mPosition == i && !childViewHolderInt.isInvalid()) {
                return null;
            }
        }
        RecyclerView.Recycler recycler = recyclerView.mRecycler;
        if (j == hu0.MAX_VALUE) {
            try {
                if (c42.a()) {
                    Trace.beginSection("RV Prefetch forced - needed next frame");
                }
            } finally {
                recyclerView.onExitLayoutOrScroll(false);
                Trace.endSection();
            }
        }
        recyclerView.onEnterLayoutOrScroll();
        RecyclerView.ViewHolder viewHolderK = recycler.k(i, false, j);
        if (viewHolderK != null) {
            if (!viewHolderK.isBound() || viewHolderK.isInvalid()) {
                recycler.a(viewHolderK, false);
            } else {
                recycler.recycleView(viewHolderK.itemView);
            }
        }
        return viewHolderK;
    }

    public final void a(RecyclerView recyclerView, int i, int i2) {
        if (recyclerView.isAttachedToWindow()) {
            if (RecyclerView.sDebugAssertionsEnabled && !this.a.contains(recyclerView)) {
                my1.k("attempting to post unregistered view!");
                return;
            } else if (this.b == 0) {
                this.b = recyclerView.getNanoTime();
                recyclerView.post(this);
            }
        }
        o oVar = recyclerView.mPrefetchRegistry;
        oVar.a = i;
        oVar.b = i2;
    }

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r11v3 */
    /* JADX WARN: Type inference failed for: r11v4, types: [int] */
    /* JADX WARN: Type inference failed for: r11v6 */
    public final void b(long j) {
        rf0 rf0Var;
        RecyclerView recyclerView;
        RecyclerView recyclerView2;
        rf0 rf0Var2;
        ArrayList arrayList = this.a;
        int size = arrayList.size();
        boolean z = false;
        int i = 0;
        for (int i2 = 0; i2 < size; i2++) {
            RecyclerView recyclerView3 = (RecyclerView) arrayList.get(i2);
            if (recyclerView3.getWindowVisibility() == 0) {
                recyclerView3.mPrefetchRegistry.a(recyclerView3, false);
                i += recyclerView3.mPrefetchRegistry.d;
            }
        }
        ArrayList arrayList2 = this.d;
        arrayList2.ensureCapacity(i);
        int i3 = 0;
        int i4 = 0;
        while (i3 < size) {
            RecyclerView recyclerView4 = (RecyclerView) arrayList.get(i3);
            if (recyclerView4.getWindowVisibility() == 0) {
                o oVar = recyclerView4.mPrefetchRegistry;
                int iAbs = Math.abs(oVar.b) + Math.abs(oVar.a);
                for (?? r11 = z; r11 < oVar.d * 2; r11 += 2) {
                    if (i4 >= arrayList2.size()) {
                        rf0Var2 = new rf0();
                        arrayList2.add(rf0Var2);
                    } else {
                        rf0Var2 = (rf0) arrayList2.get(i4);
                    }
                    int[] iArr = oVar.c;
                    int i5 = iArr[r11 + 1];
                    if (i5 <= iAbs) {
                        z = true;
                    }
                    rf0Var2.neededNextFrame = z;
                    rf0Var2.viewVelocity = iAbs;
                    rf0Var2.distanceToItem = i5;
                    rf0Var2.view = recyclerView4;
                    rf0Var2.position = iArr[r11];
                    i4++;
                    z = false;
                }
            }
            i3++;
            z = false;
        }
        Collections.sort(arrayList2, f);
        for (int i6 = 0; i6 < arrayList2.size() && (recyclerView = (rf0Var = (rf0) arrayList2.get(i6)).view) != null; i6++) {
            RecyclerView.ViewHolder viewHolderC = c(recyclerView, rf0Var.position, rf0Var.neededNextFrame ? Long.MAX_VALUE : j);
            if (viewHolderC != null && viewHolderC.mNestedRecyclerView != null && viewHolderC.isBound() && !viewHolderC.isInvalid() && (recyclerView2 = viewHolderC.mNestedRecyclerView.get()) != null) {
                if (recyclerView2.mDataSetHasChangedAfterLayout && recyclerView2.mChildHelper.h() != 0) {
                    recyclerView2.removeAndRecycleViews();
                }
                o oVar2 = recyclerView2.mPrefetchRegistry;
                oVar2.a(recyclerView2, true);
                if (oVar2.d != 0) {
                    try {
                        Trace.beginSection(j == hu0.MAX_VALUE ? "RV Nested Prefetch" : "RV Nested Prefetch forced - needed next frame");
                        RecyclerView.State state = recyclerView2.mState;
                        RecyclerView.Adapter adapter = recyclerView2.mAdapter;
                        state.e = (byte) 1;
                        state.f = adapter.getItemCount();
                        state.h = false;
                        state.i = false;
                        state.j = false;
                        for (int i7 = 0; i7 < oVar2.d * 2; i7 += 2) {
                            c(recyclerView2, oVar2.c[i7], j);
                        }
                        Trace.endSection();
                    } catch (Throwable th) {
                        Trace.endSection();
                        throw th;
                    }
                }
            }
            rf0Var.neededNextFrame = false;
            rf0Var.viewVelocity = 0;
            rf0Var.distanceToItem = 0;
            rf0Var.view = null;
            rf0Var.position = 0;
        }
    }

    @Override // java.lang.Runnable
    public final void run() {
        ArrayList arrayList = this.a;
        try {
            Trace.beginSection("RV Prefetch");
            if (!arrayList.isEmpty()) {
                int size = arrayList.size();
                long jMax = 0;
                for (int i = 0; i < size; i++) {
                    RecyclerView recyclerView = (RecyclerView) arrayList.get(i);
                    if (recyclerView.getWindowVisibility() == 0) {
                        jMax = Math.max(recyclerView.getDrawingTime(), jMax);
                    }
                }
                if (jMax != 0) {
                    b(TimeUnit.MILLISECONDS.toNanos(jMax) + this.c);
                }
            }
        } finally {
            this.b = 0L;
            Trace.endSection();
        }
    }
}
