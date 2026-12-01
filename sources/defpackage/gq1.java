package defpackage;

import android.os.Bundle;
import androidx.lifecycle.SavedStateHandle;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class gq1 {
    public static SavedStateHandle a(Bundle bundle, Bundle bundle2) {
        if (bundle == null) {
            bundle = bundle2;
        }
        if (bundle == null) {
            return new SavedStateHandle();
        }
        ClassLoader classLoader = SavedStateHandle.class.getClassLoader();
        classLoader.getClass();
        bundle.setClassLoader(classLoader);
        return new SavedStateHandle(uy1.i(bundle));
    }
}
