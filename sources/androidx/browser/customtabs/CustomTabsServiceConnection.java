package androidx.browser.customtabs;

import android.content.ComponentName;
import android.content.Context;
import android.content.ServiceConnection;
import android.os.IBinder;
import android.os.IInterface;
import defpackage.my1;
import defpackage.nj0;
import defpackage.oj0;
import defpackage.tu;
import defpackage.yu;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class CustomTabsServiceConnection implements ServiceConnection {
    public Context a;

    public abstract void onCustomTabsServiceConnected(ComponentName componentName, CustomTabsClient customTabsClient);

    @Override // android.content.ServiceConnection
    public final void onServiceConnected(ComponentName componentName, IBinder iBinder) {
        oj0 oj0Var;
        if (this.a == null) {
            my1.k("Custom Tabs Service connected before an applicationcontext has been provided.");
            return;
        }
        int i = yu.a;
        if (iBinder == null) {
            oj0Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface(oj0.DESCRIPTOR);
            if (iInterfaceQueryLocalInterface == null || !(iInterfaceQueryLocalInterface instanceof oj0)) {
                nj0 nj0Var = new nj0();
                nj0Var.a = iBinder;
                oj0Var = nj0Var;
            } else {
                oj0Var = (oj0) iInterfaceQueryLocalInterface;
            }
        }
        onCustomTabsServiceConnected(componentName, new tu(oj0Var, componentName, this.a));
    }
}
