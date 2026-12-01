package defpackage;

import android.view.View;
import com.google.android.material.datepicker.MaterialDatePicker;
import com.google.android.material.datepicker.MaterialPickerOnPositiveButtonClickListener;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class jx0 implements View.OnClickListener {
    public final /* synthetic */ byte a;
    public final /* synthetic */ MaterialDatePicker b;

    public /* synthetic */ jx0(MaterialDatePicker materialDatePicker, byte b) {
        this.a = b;
        this.b = materialDatePicker;
    }

    @Override // android.view.View.OnClickListener
    public final void onClick(View view) {
        byte b = this.a;
        MaterialDatePicker materialDatePicker = this.b;
        switch (b) {
            case 0:
                Iterator it = materialDatePicker.a.iterator();
                while (it.hasNext()) {
                    ((MaterialPickerOnPositiveButtonClickListener) it.next()).onPositiveButtonClick(materialDatePicker.getSelection());
                }
                materialDatePicker.dismiss();
                break;
            default:
                Iterator it2 = materialDatePicker.b.iterator();
                while (it2.hasNext()) {
                    ((View.OnClickListener) it2.next()).onClick(view);
                }
                materialDatePicker.dismiss();
                break;
        }
    }
}
