package defpackage;

import android.view.View;
import android.widget.EditText;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class qn implements View.OnFocusChangeListener {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ qn(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // android.view.View.OnFocusChangeListener
    public final void onFocusChange(View view, boolean z) {
        byte b = this.a;
        Object obj = this.b;
        switch (b) {
            case 0:
                sn snVar = (sn) obj;
                snVar.s(snVar.t());
                break;
            case 1:
                for (EditText editText : (EditText[]) obj) {
                    if (editText.hasFocus()) {
                    }
                    break;
                }
                vd2.e(view, false);
                break;
            default:
                o10 o10Var = (o10) obj;
                o10Var.l = z;
                o10Var.p();
                if (!z) {
                    o10Var.s(false);
                    o10Var.m = false;
                }
                break;
        }
    }
}
