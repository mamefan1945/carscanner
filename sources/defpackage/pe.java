package defpackage;

import android.content.Context;
import android.content.pm.PackageManager;
import android.os.IBinder;
import android.view.MenuItem;
import androidx.core.internal.view.SupportMenuItem;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class pe {
    public final Object a;
    public Object b;

    public /* synthetic */ pe(Object obj) {
        this.a = obj;
    }

    public MenuItem a(MenuItem menuItem) {
        if (!(menuItem instanceof SupportMenuItem)) {
            return menuItem;
        }
        SupportMenuItem supportMenuItem = (SupportMenuItem) menuItem;
        qv1 qv1Var = (qv1) this.b;
        if (qv1Var == null) {
            qv1Var = new qv1(0);
            this.b = qv1Var;
        }
        MenuItem menuItem2 = (MenuItem) qv1Var.get(supportMenuItem);
        if (menuItem2 != null) {
            return menuItem2;
        }
        yz0 yz0Var = new yz0((Context) this.a, supportMenuItem);
        ((qv1) this.b).put(supportMenuItem, yz0Var);
        return yz0Var;
    }

    public abstract Object b(IBinder iBinder);

    public Object c(Context context) throws qk1 {
        Context contextCreatePackageContext;
        Object obj = this.b;
        if (obj != null) {
            return obj;
        }
        e03.g(context);
        int i = ah0.GOOGLE_PLAY_SERVICES_VERSION_CODE;
        try {
            contextCreatePackageContext = context.createPackageContext("com.google.android.gms", 3);
        } catch (PackageManager.NameNotFoundException unused) {
            contextCreatePackageContext = null;
        }
        if (contextCreatePackageContext == null) {
            throw new qk1("Could not get remote context.");
        }
        try {
            Object objB = b((IBinder) contextCreatePackageContext.getClassLoader().loadClass((String) this.a).newInstance());
            this.b = objB;
            return objB;
        } catch (ClassNotFoundException e) {
            throw new qk1("Could not load creator class.", e);
        } catch (IllegalAccessException e2) {
            throw new qk1("Could not access creator.", e2);
        } catch (InstantiationException e3) {
            throw new qk1("Could not instantiate creator.", e3);
        }
    }
}
