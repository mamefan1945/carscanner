package defpackage;

import androidx.appcompat.widget.AppCompatTextView;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ga extends gv0 {
    public final /* synthetic */ AppCompatTextView f;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public ga(AppCompatTextView appCompatTextView) {
        super((Object) appCompatTextView, (byte) 7);
        this.f = appCompatTextView;
    }

    @Override // defpackage.gv0, defpackage.fa
    public final void k(int i) {
        super/*android.widget.TextView*/.setLastBaselineToBottomHeight(i);
    }

    @Override // defpackage.gv0, defpackage.fa
    public final void o(int i) {
        super/*android.widget.TextView*/.setFirstBaselineToTopHeight(i);
    }
}
