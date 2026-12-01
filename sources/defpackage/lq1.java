package defpackage;

import androidx.lifecycle.ViewModelStoreOwner;
import androidx.lifecycle.viewmodel.CreationExtras;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class lq1 implements CreationExtras.Key {
    public final String toString() {
        int iHashCode = hashCode();
        px2.e(16);
        String string = Integer.toString(iHashCode, 16);
        string.getClass();
        return "CreationExtras.Key@" + string + "<" + pj1.a(ViewModelStoreOwner.class).getSimpleName() + ">";
    }
}
