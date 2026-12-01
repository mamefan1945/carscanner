package defpackage;

import android.text.method.PasswordTransformationMethod;
import android.view.View;
import android.widget.EditText;
import com.google.android.material.textfield.b;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class qa1 extends m50 {
    public final int e;
    public EditText f;
    public final on g;

    public qa1(b bVar, int i) {
        super(bVar);
        this.e = fg1.design_password_eye;
        this.g = new on(this, (byte) 3);
        if (i != 0) {
            this.e = i;
        }
    }

    @Override // defpackage.m50
    public final void b() {
        p();
    }

    @Override // defpackage.m50
    public final int c() {
        return qh1.password_toggle_content_description;
    }

    @Override // defpackage.m50
    public final int d() {
        return this.e;
    }

    @Override // defpackage.m50
    public final View.OnClickListener f() {
        return this.g;
    }

    @Override // defpackage.m50
    public final boolean j() {
        return true;
    }

    @Override // defpackage.m50
    public final boolean k() {
        EditText editText = this.f;
        return !(editText != null && (editText.getTransformationMethod() instanceof PasswordTransformationMethod));
    }

    @Override // defpackage.m50
    public final void l(EditText editText) {
        this.f = editText;
        p();
    }

    @Override // defpackage.m50
    public final void q() {
        EditText editText = this.f;
        if (editText != null) {
            if (editText.getInputType() == 16 || editText.getInputType() == 128 || editText.getInputType() == 144 || editText.getInputType() == 224) {
                this.f.setTransformationMethod(PasswordTransformationMethod.getInstance());
            }
        }
    }

    @Override // defpackage.m50
    public final void r() {
        EditText editText = this.f;
        if (editText != null) {
            editText.setTransformationMethod(PasswordTransformationMethod.getInstance());
        }
    }
}
