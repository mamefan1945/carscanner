package defpackage;

import android.view.View;
import com.google.android.material.timepicker.MaterialTimePicker;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class sx0 implements View.OnClickListener {
    public final /* synthetic */ byte a;
    public final /* synthetic */ MaterialTimePicker b;

    public /* synthetic */ sx0(MaterialTimePicker materialTimePicker, byte b) {
        this.a = b;
        this.b = materialTimePicker;
    }

    @Override // android.view.View.OnClickListener
    public final void onClick(View view) {
        byte b = this.a;
        MaterialTimePicker materialTimePicker = this.b;
        switch (b) {
            case 0:
                Iterator it = materialTimePicker.a.iterator();
                while (it.hasNext()) {
                    ((View.OnClickListener) it.next()).onClick(view);
                }
                materialTimePicker.dismiss();
                break;
            case 1:
                Iterator it2 = materialTimePicker.b.iterator();
                while (it2.hasNext()) {
                    ((View.OnClickListener) it2.next()).onClick(view);
                }
                materialTimePicker.dismiss();
                break;
            default:
                materialTimePicker.t = materialTimePicker.t == 0 ? 1 : 0;
                materialTimePicker.f(materialTimePicker.r);
                break;
        }
    }
}
