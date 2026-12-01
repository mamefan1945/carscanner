package androidx.core.view;

import android.graphics.Rect;
import androidx.core.graphics.Insets;
import defpackage.jj1;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class j {
    public final WindowInsetsCompat a;
    public Insets[] b;
    public DisplayShapeCompat c;
    public final Rect[][] d;
    public final Rect[][] e;

    public j(WindowInsetsCompat windowInsetsCompat) {
        this.d = new Rect[10][];
        this.e = new Rect[10][];
        this.a = windowInsetsCompat;
        c(windowInsetsCompat);
    }

    public final void a() {
        Insets[] insetsArr = this.b;
        if (insetsArr != null) {
            Insets insets = insetsArr[0];
            Insets insets2 = insetsArr[1];
            WindowInsetsCompat windowInsetsCompat = this.a;
            if (insets2 == null) {
                insets2 = windowInsetsCompat.getInsets(2);
            }
            if (insets == null) {
                insets = windowInsetsCompat.getInsets(1);
            }
            o(Insets.max(insets, insets2));
            Insets insets3 = this.b[WindowInsetsCompat.Type.a(16)];
            if (insets3 != null) {
                n(insets3);
            }
            Insets insets4 = this.b[WindowInsetsCompat.Type.a(32)];
            if (insets4 != null) {
                j(insets4);
            }
            Insets insets5 = this.b[WindowInsetsCompat.Type.a(64)];
            if (insets5 != null) {
                p(insets5);
            }
        }
    }

    public abstract WindowInsetsCompat b();

    public void c(WindowInsetsCompat windowInsetsCompat) {
        for (int i = 1; i <= 512; i <<= 1) {
            List<Rect> boundingRects = windowInsetsCompat.getBoundingRects(i);
            int iA = WindowInsetsCompat.Type.a(i);
            this.d[iA] = (Rect[]) boundingRects.toArray(new Rect[boundingRects.size()]);
            if (i != 8) {
                List<Rect> boundingRectsIgnoringVisibility = windowInsetsCompat.getBoundingRectsIgnoringVisibility(i);
                this.e[iA] = (Rect[]) boundingRectsIgnoringVisibility.toArray(new Rect[boundingRectsIgnoringVisibility.size()]);
            }
        }
    }

    public void d(int i, List<Rect> list) {
        for (int i2 = 1; i2 <= 512; i2 <<= 1) {
            if ((i & i2) != 0) {
                this.d[WindowInsetsCompat.Type.a(i2)] = (Rect[]) list.toArray(new Rect[list.size()]);
            }
        }
    }

    public void e(int i, List<Rect> list) {
        if ((i & 8) != 0) {
            jj1.h("Maximum bounding rects not available for IME");
            return;
        }
        for (int i2 = 1; i2 <= 512; i2 <<= 1) {
            if ((i & i2) != 0) {
                this.e[WindowInsetsCompat.Type.a(i2)] = (Rect[]) list.toArray(new Rect[list.size()]);
            }
        }
    }

    public void g(DisplayShapeCompat displayShapeCompat) {
        this.c = displayShapeCompat;
    }

    public void h(int i, Insets insets) {
        if (this.b == null) {
            this.b = new Insets[10];
        }
        for (int i2 = 1; i2 <= 512; i2 <<= 1) {
            if ((i & i2) != 0) {
                this.b[WindowInsetsCompat.Type.a(i2)] = insets;
            }
        }
    }

    public void i(int i, Insets insets) {
        if (i != 8) {
            return;
        }
        jj1.h("Ignoring visibility inset not available for IME");
    }

    public abstract void m(Insets insets);

    public abstract void o(Insets insets);

    public j() {
        this(new WindowInsetsCompat((WindowInsetsCompat) null));
    }

    public void f(DisplayCutoutCompat displayCutoutCompat) {
    }

    public void j(Insets insets) {
    }

    public void k(Rect rect) {
    }

    public void n(Insets insets) {
    }

    public void p(Insets insets) {
    }

    public void l(int i, RoundedCornerCompat roundedCornerCompat) {
    }

    public void q(int i, boolean z) {
    }
}
