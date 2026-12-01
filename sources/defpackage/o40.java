package defpackage;

import android.text.InputFilter;
import android.text.method.TransformationMethod;
import android.widget.TextView;
import androidx.emoji2.text.EmojiCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class o40 extends pw2 {
    public final n40 g;

    public o40(TextView textView) {
        this.g = new n40(textView);
    }

    @Override // defpackage.pw2
    public final InputFilter[] d(InputFilter[] inputFilterArr) {
        return !EmojiCompat.isConfigured() ? inputFilterArr : this.g.d(inputFilterArr);
    }

    @Override // defpackage.pw2
    public final boolean f() {
        return this.g.i;
    }

    @Override // defpackage.pw2
    public final void j(boolean z) {
        if (EmojiCompat.isConfigured()) {
            this.g.j(z);
        }
    }

    @Override // defpackage.pw2
    public final void k(boolean z) {
        boolean zIsConfigured = EmojiCompat.isConfigured();
        n40 n40Var = this.g;
        if (zIsConfigured) {
            n40Var.k(z);
        } else {
            n40Var.i = z;
        }
    }

    @Override // defpackage.pw2
    public final void p() {
        if (EmojiCompat.isConfigured()) {
            this.g.p();
        }
    }

    @Override // defpackage.pw2
    public final TransformationMethod q(TransformationMethod transformationMethod) {
        return !EmojiCompat.isConfigured() ? transformationMethod : this.g.q(transformationMethod);
    }
}
