package defpackage;

import android.text.Editable;
import android.text.method.PasswordTransformationMethod;
import android.view.View;
import android.widget.EditText;
import com.google.android.material.datepicker.MaterialDatePicker;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class on implements View.OnClickListener {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ on(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // android.view.View.OnClickListener
    public final void onClick(View view) {
        byte b = this.a;
        int i = 0;
        Object obj = this.b;
        switch (b) {
            case 0:
                sn snVar = (sn) obj;
                EditText editText = snVar.i;
                if (editText != null) {
                    Editable text = editText.getText();
                    if (text != null) {
                        text.clear();
                    }
                    snVar.p();
                    break;
                }
                break;
            case 1:
                ((o10) obj).t();
                break;
            case 2:
                MaterialDatePicker materialDatePicker = (MaterialDatePicker) obj;
                materialDatePicker.A.setEnabled(materialDatePicker.f().isSelectionComplete());
                materialDatePicker.y.toggle();
                materialDatePicker.n = materialDatePicker.n != 1 ? 1 : 0;
                materialDatePicker.j(materialDatePicker.y);
                materialDatePicker.i();
                break;
            default:
                qa1 qa1Var = (qa1) obj;
                EditText editText2 = qa1Var.f;
                if (editText2 != null) {
                    int selectionEnd = editText2.getSelectionEnd();
                    EditText editText3 = qa1Var.f;
                    if (editText3 != null && (editText3.getTransformationMethod() instanceof PasswordTransformationMethod)) {
                        i = 1;
                    }
                    EditText editText4 = qa1Var.f;
                    if (i != 0) {
                        editText4.setTransformationMethod(null);
                    } else {
                        editText4.setTransformationMethod(PasswordTransformationMethod.getInstance());
                    }
                    if (selectionEnd >= 0) {
                        qa1Var.f.setSelection(selectionEnd);
                    }
                    qa1Var.p();
                    break;
                }
                break;
        }
    }
}
