package defpackage;

import android.graphics.Rect;
import android.view.WindowInsets;
import androidx.core.view.WindowInsetsCompat;
import androidx.core.view.m;
import androidx.core.view.p;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class tf2 extends m {
    public tf2(WindowInsetsCompat windowInsetsCompat, WindowInsets windowInsets) {
        super(windowInsetsCompat, windowInsets);
    }

    @Override // androidx.core.view.k, androidx.core.view.n
    public List<Rect> f(int i) {
        return this.c.getBoundingRects(p.a(i));
    }

    @Override // androidx.core.view.k, androidx.core.view.n
    public List<Rect> g(int i) {
        return this.c.getBoundingRectsIgnoringVisibility(p.a(i));
    }

    public tf2(WindowInsetsCompat windowInsetsCompat, tf2 tf2Var) {
        super(windowInsetsCompat, tf2Var);
    }

    @Override // androidx.core.view.k, androidx.core.view.n
    public void t() {
    }
}
