package defpackage;

import android.net.Uri;
import android.os.Bundle;
import android.os.IInterface;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public interface mj0 extends IInterface {
    public static final String DESCRIPTOR = "android$support$customtabs$ICustomTabsCallback".replace('$', '.');

    Bundle K(String str, Bundle bundle);

    void S0(String str, Bundle bundle);

    void V(Bundle bundle);

    void V0(Bundle bundle);

    void X0(int i, Uri uri, boolean z, Bundle bundle);

    void b0(Bundle bundle);

    void j0(int i, int i2, Bundle bundle);

    void onNavigationEvent(int i, Bundle bundle);

    void onWarmupCompleted(Bundle bundle);

    void t0(String str, Bundle bundle);

    void y(int i, int i2, int i3, int i4, int i5, Bundle bundle);
}
