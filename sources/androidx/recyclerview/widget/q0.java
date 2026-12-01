package androidx.recyclerview.widget;

import android.view.View;
import android.view.ViewGroup;
import defpackage.cb2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class q0 implements cb2 {
    public final /* synthetic */ RecyclerView.LayoutManager a;

    public q0(RecyclerView.LayoutManager layoutManager) {
        this.a = layoutManager;
    }

    @Override // defpackage.cb2
    public final int a(View view) {
        return this.a.getDecoratedTop(view) - ((ViewGroup.MarginLayoutParams) ((RecyclerView.LayoutParams) view.getLayoutParams())).topMargin;
    }

    @Override // defpackage.cb2
    public final int b() {
        return this.a.getPaddingTop();
    }

    @Override // defpackage.cb2
    public final int c() {
        RecyclerView.LayoutManager layoutManager = this.a;
        return layoutManager.getHeight() - layoutManager.getPaddingBottom();
    }

    @Override // defpackage.cb2
    public final View d(int i) {
        return this.a.getChildAt(i);
    }

    @Override // defpackage.cb2
    public final int e(View view) {
        return this.a.getDecoratedBottom(view) + ((ViewGroup.MarginLayoutParams) ((RecyclerView.LayoutParams) view.getLayoutParams())).bottomMargin;
    }
}
