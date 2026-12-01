package defpackage;

import android.content.Context;
import android.content.pm.ApplicationInfo;
import android.content.pm.PackageInfo;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class x91 {
    protected final Context zza;

    public x91(Context context) {
        this.zza = context;
    }

    public final ApplicationInfo a(int i, String str) {
        return this.zza.getPackageManager().getApplicationInfo(str, i);
    }

    public final PackageInfo b(int i, String str) {
        return this.zza.getPackageManager().getPackageInfo(str, i);
    }
}
