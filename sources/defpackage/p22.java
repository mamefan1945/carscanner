package defpackage;

import android.text.Editable;
import android.text.TextUtils;
import com.google.android.material.textfield.b;
import com.google.android.material.timepicker.g;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class p22 extends x12 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ p22(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // android.text.TextWatcher
    public final void afterTextChanged(Editable editable) {
        byte b = this.a;
        Object obj = this.b;
        switch (b) {
            case 0:
                j22 j22Var = ((g) obj).b;
                try {
                    if (TextUtils.isEmpty(editable)) {
                        j22Var.d(0);
                    } else {
                        j22Var.d(Integer.parseInt(editable.toString()));
                    }
                } catch (NumberFormatException unused) {
                    return;
                }
                break;
            case 1:
                j22 j22Var2 = ((g) obj).b;
                try {
                    if (TextUtils.isEmpty(editable)) {
                        j22Var2.c(0);
                    } else {
                        j22Var2.c(Integer.parseInt(editable.toString()));
                    }
                } catch (NumberFormatException unused2) {
                    return;
                }
                break;
            default:
                ((b) obj).c().a();
                break;
        }
    }

    @Override // defpackage.x12, android.text.TextWatcher
    public void beforeTextChanged(CharSequence charSequence, int i, int i2, int i3) {
        switch (this.a) {
            case 2:
                ((b) this.b).c().b();
                break;
        }
    }
}
