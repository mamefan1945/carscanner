package defpackage;

import android.graphics.Rect;
import androidx.core.view.WindowInsetsCompat;
import androidx.core.view.p;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class of2 extends nf2 {
    public of2() {
    }

    @Override // defpackage.nf2, androidx.core.view.j
    public void d(int i, List<Rect> list) {
        this.f.setBoundingRects(p.a(i), list);
    }

    @Override // defpackage.nf2, androidx.core.view.j
    public void e(int i, List<Rect> list) {
        this.f.setBoundingRectsIgnoringVisibility(p.a(i), list);
    }

    public of2(WindowInsetsCompat windowInsetsCompat) {
        super(windowInsetsCompat);
    }
}
