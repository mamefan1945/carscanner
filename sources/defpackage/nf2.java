package defpackage;

import android.graphics.Insets;
import android.graphics.Rect;
import android.view.WindowInsets;
import androidx.core.view.WindowInsetsCompat;
import androidx.core.view.p;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class nf2 extends mf2 {
    public boolean g;
    public boolean h;

    public nf2(WindowInsetsCompat windowInsetsCompat) {
        super(windowInsetsCompat);
        this.g = false;
        this.h = false;
        if (windowInsetsCompat.isConsumed()) {
            return;
        }
        this.g = true;
        this.h = true;
    }

    @Override // androidx.core.view.j
    public void d(int i, List<Rect> list) {
        int iA = p.a(i);
        this.f.setBoundingRects(iA, list);
        if (this.g) {
            return;
        }
        this.g = true;
        WindowInsets.Builder builder = this.f;
        Insets unused = Insets.NONE;
        builder.setInsets(iA, Insets.NONE);
    }

    @Override // androidx.core.view.j
    public void e(int i, List<Rect> list) {
        int iA = p.a(i);
        this.f.setBoundingRectsIgnoringVisibility(iA, list);
        if (this.h) {
            return;
        }
        this.h = true;
        WindowInsets.Builder builder = this.f;
        Insets unused = Insets.NONE;
        builder.setInsetsIgnoringVisibility(iA, Insets.NONE);
    }

    @Override // defpackage.mf2, defpackage.kf2, androidx.core.view.j
    public void h(int i, androidx.core.graphics.Insets insets) {
        super.h(i, insets);
        this.g = true;
    }

    @Override // defpackage.mf2, defpackage.kf2, androidx.core.view.j
    public void i(int i, androidx.core.graphics.Insets insets) {
        super.i(i, insets);
        this.h = true;
    }

    public nf2() {
        this.g = false;
        this.h = false;
    }

    @Override // androidx.core.view.j
    public void c(WindowInsetsCompat windowInsetsCompat) {
    }
}
