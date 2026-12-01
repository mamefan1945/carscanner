package androidx.activity.result.contract;

import android.content.Context;
import android.content.Intent;
import android.content.pm.ResolveInfo;
import android.os.Build;
import android.os.ext.SdkExtensions;
import defpackage.tp;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c {
    public static ResolveInfo a(Context context) {
        return context.getPackageManager().resolveActivity(new Intent(ActivityResultContracts.PickVisualMedia.ACTION_SYSTEM_FALLBACK_PICK_IMAGES), 1114112);
    }

    public static String b(ActivityResultContracts.PickVisualMedia.VisualMediaType visualMediaType) {
        visualMediaType.getClass();
        if (visualMediaType instanceof f) {
            return "image/*";
        }
        if (visualMediaType instanceof h) {
            return "video/*";
        }
        if (visualMediaType instanceof e) {
            return null;
        }
        throw new tp();
    }

    public static boolean c() {
        int i = Build.VERSION.SDK_INT;
        if (i >= 33) {
            return true;
        }
        return i >= 30 && SdkExtensions.getExtensionVersion(30) >= 2;
    }
}
