package defpackage;

import com.google.android.material.datepicker.CalendarConstraints;
import com.google.android.material.datepicker.OnSelectionChangedListener;
import com.google.android.material.datepicker.f;
import com.google.android.material.textfield.TextInputLayout;
import java.text.SimpleDateFormat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class si1 extends f {
    public final /* synthetic */ byte i;
    public final /* synthetic */ TextInputLayout j;
    public final /* synthetic */ TextInputLayout k;
    public final /* synthetic */ OnSelectionChangedListener l;
    public final /* synthetic */ ti1 m;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ si1(ti1 ti1Var, String str, SimpleDateFormat simpleDateFormat, TextInputLayout textInputLayout, CalendarConstraints calendarConstraints, TextInputLayout textInputLayout2, TextInputLayout textInputLayout3, OnSelectionChangedListener onSelectionChangedListener, byte b) {
        super(str, simpleDateFormat, textInputLayout, calendarConstraints);
        this.i = b;
        this.m = ti1Var;
        this.j = textInputLayout2;
        this.k = textInputLayout3;
        this.l = onSelectionChangedListener;
    }

    @Override // com.google.android.material.datepicker.f
    public final void a() {
        byte b = this.i;
        OnSelectionChangedListener onSelectionChangedListener = this.l;
        TextInputLayout textInputLayout = this.k;
        TextInputLayout textInputLayout2 = this.j;
        ti1 ti1Var = this.m;
        switch (b) {
            case 0:
                ti1Var.e = null;
                ti1Var.a(textInputLayout2, textInputLayout, onSelectionChangedListener);
                break;
            default:
                ti1Var.f = null;
                ti1Var.a(textInputLayout2, textInputLayout, onSelectionChangedListener);
                break;
        }
    }

    @Override // com.google.android.material.datepicker.f
    public final void b(Long l) {
        byte b = this.i;
        OnSelectionChangedListener onSelectionChangedListener = this.l;
        TextInputLayout textInputLayout = this.k;
        TextInputLayout textInputLayout2 = this.j;
        ti1 ti1Var = this.m;
        switch (b) {
            case 0:
                ti1Var.e = l;
                ti1Var.a(textInputLayout2, textInputLayout, onSelectionChangedListener);
                break;
            default:
                ti1Var.f = l;
                ti1Var.a(textInputLayout2, textInputLayout, onSelectionChangedListener);
                break;
        }
    }
}
