package defpackage;

import android.view.View;
import androidx.core.view.OnApplyWindowInsetsListener;
import androidx.core.view.WindowInsetsCompat;
import com.google.android.material.appbar.MaterialToolbar;
import com.google.android.material.search.SearchView;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class wr1 implements sd2, OnApplyWindowInsetsListener {
    public final /* synthetic */ SearchView a;

    public /* synthetic */ wr1(SearchView searchView) {
        this.a = searchView;
    }

    @Override // defpackage.sd2
    public WindowInsetsCompat a(View view, WindowInsetsCompat windowInsetsCompat, td2 td2Var) {
        int i = SearchView.D;
        MaterialToolbar materialToolbar = this.a.g;
        boolean zF = vd2.f(materialToolbar);
        materialToolbar.setPadding(windowInsetsCompat.getSystemWindowInsetLeft() + (zF ? td2Var.end : td2Var.start), td2Var.top, windowInsetsCompat.getSystemWindowInsetRight() + (zF ? td2Var.start : td2Var.end), td2Var.bottom);
        return windowInsetsCompat;
    }

    @Override // androidx.core.view.OnApplyWindowInsetsListener
    public WindowInsetsCompat onApplyWindowInsets(View view, WindowInsetsCompat windowInsetsCompat) {
        int i = SearchView.D;
        this.a.d(windowInsetsCompat);
        return windowInsetsCompat;
    }
}
