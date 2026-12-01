package androidx.recyclerview.widget;

import android.view.View;
import android.view.ViewGroup;
import defpackage.cb2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class p0 implements cb2 {
    public final /* synthetic */ RecyclerView.LayoutManager a;

    public p0(RecyclerView.LayoutManager layoutManager) {
        this.a = layoutManager;
    }

    @Override // defpackage.cb2
    public final int a(View view) {
        return this.a.getDecoratedLeft(view) - ((ViewGroup.MarginLayoutParams) ((RecyclerView.LayoutParams) view.getLayoutParams())).leftMargin;
    }

    @Override // defpackage.cb2
    public final int b() {
        return this.a.getPaddingLeft();
    }

    @Override // defpackage.cb2
    public final int c() {
        RecyclerView.LayoutManager layoutManager = this.a;
        return layoutManager.getWidth() - layoutManager.getPaddingRight();
    }

    @Override // defpackage.cb2
    public final View d(int i) {
        return this.a.getChildAt(i);
    }

    @Override // defpackage.cb2
    public final int e(View view) {
        return this.a.getDecoratedRight(view) + ((ViewGroup.MarginLayoutParams) ((RecyclerView.LayoutParams) view.getLayoutParams())).rightMargin;
    }
}
