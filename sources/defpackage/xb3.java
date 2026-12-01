package defpackage;

import android.util.Log;
import com.google.android.ump.FormError;
import java.io.IOException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xb3 extends Exception {
    public final byte a;

    /* JADX WARN: Multi-variable type inference failed */
    public xb3(int i, String str) {
        super(str);
        this.a = i;
    }

    public final FormError a() {
        if (getCause() == null) {
            Log.w("UserMessagingPlatform", super.getMessage());
        } else {
            Log.w("UserMessagingPlatform", super.getMessage(), getCause());
        }
        return new FormError(this.a, super.getMessage());
    }

    /* JADX WARN: Multi-variable type inference failed */
    public xb3(int i, String str, IOException iOException) {
        super(str, iOException);
        this.a = i;
    }
}
