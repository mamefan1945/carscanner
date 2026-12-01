package androidx.core.view.autofill;

import android.view.autofill.AutofillId;
import defpackage.s0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class AutofillIdCompat {
    public final Object a;

    public AutofillIdCompat(AutofillId autofillId) {
        this.a = autofillId;
    }

    public static AutofillIdCompat toAutofillIdCompat(AutofillId autofillId) {
        return new AutofillIdCompat(autofillId);
    }

    public AutofillId toAutofillId() {
        return s0.l(this.a);
    }
}
