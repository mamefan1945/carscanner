package defpackage;

import androidx.appcompat.widget.AppCompatTextView;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ha extends ga {
    public final /* synthetic */ AppCompatTextView g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public ha(AppCompatTextView appCompatTextView) {
        super(appCompatTextView);
        this.g = appCompatTextView;
    }

    @Override // defpackage.gv0, defpackage.fa
    public final void q(int i, float f) {
        super/*android.widget.TextView*/.setLineHeight(i, f);
    }
}
