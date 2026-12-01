package defpackage;

import android.view.View;
import android.view.ViewGroup;
import android.widget.BaseAdapter;
import androidx.appcompat.app.ActionBar;
import androidx.appcompat.widget.ScrollingTabContainerView;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class lr1 extends BaseAdapter {
    public final /* synthetic */ ScrollingTabContainerView a;

    public lr1(ScrollingTabContainerView scrollingTabContainerView) {
        this.a = scrollingTabContainerView;
    }

    @Override // android.widget.Adapter
    public final int getCount() {
        return this.a.c.getChildCount();
    }

    @Override // android.widget.Adapter
    public final Object getItem(int i) {
        return ((nr1) this.a.c.getChildAt(i)).a;
    }

    @Override // android.widget.Adapter
    public final long getItemId(int i) {
        return i;
    }

    @Override // android.widget.Adapter
    public final View getView(int i, View view, ViewGroup viewGroup) {
        if (view == null) {
            return this.a.a((ActionBar.Tab) getItem(i), true);
        }
        nr1 nr1Var = (nr1) view;
        nr1Var.a = (ActionBar.Tab) getItem(i);
        nr1Var.a();
        return view;
    }
}
