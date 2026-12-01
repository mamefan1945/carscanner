package androidx.emoji2.viewsintegration;

import android.text.InputFilter;
import android.text.method.TransformationMethod;
import android.widget.TextView;
import defpackage.n40;
import defpackage.nc1;
import defpackage.o40;
import defpackage.pw2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class EmojiTextViewHelper {
    public final pw2 a;

    public EmojiTextViewHelper(TextView textView, boolean z) {
        nc1.f(textView, "textView cannot be null");
        if (z) {
            this.a = new n40(textView);
        } else {
            this.a = new o40(textView);
        }
    }

    public InputFilter[] getFilters(InputFilter[] inputFilterArr) {
        return this.a.d(inputFilterArr);
    }

    public boolean isEnabled() {
        return this.a.f();
    }

    public void setAllCaps(boolean z) {
        this.a.j(z);
    }

    public void setEnabled(boolean z) {
        this.a.k(z);
    }

    public void updateTransformationMethod() {
        this.a.p();
    }

    public TransformationMethod wrapTransformationMethod(TransformationMethod transformationMethod) {
        return this.a.q(transformationMethod);
    }

    public EmojiTextViewHelper(TextView textView) {
        this(textView, true);
    }
}
