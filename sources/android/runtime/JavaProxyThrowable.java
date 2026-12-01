package android.runtime;

import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class JavaProxyThrowable extends Error implements IGCUserPeer {
    public static final String __md_methods = "";
    public ArrayList a;

    static {
        Runtime.register("Android.Runtime.JavaProxyThrowable, Mono.Android", JavaProxyThrowable.class, "");
    }

    public JavaProxyThrowable(String str, Throwable th, boolean z, boolean z2) {
        super(str, th, z, z2);
        if (getClass() == JavaProxyThrowable.class) {
            TypeManager.Activate("Android.Runtime.JavaProxyThrowable, Mono.Android", "System.String, System.Runtime:Java.Lang.Throwable, Mono.Android:System.Boolean, System.Runtime:System.Boolean, System.Runtime", this, new Object[]{str, th, Boolean.valueOf(z), Boolean.valueOf(z2)});
        }
    }

    @Override // mono.android.IGCUserPeer
    public final void monodroidAddReference(Object obj) {
        ArrayList arrayList = this.a;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.a = arrayList;
        }
        arrayList.add(obj);
    }

    @Override // mono.android.IGCUserPeer
    public final void monodroidClearReferences() {
        ArrayList arrayList = this.a;
        if (arrayList != null) {
            arrayList.clear();
        }
    }

    public JavaProxyThrowable() {
        if (getClass() == JavaProxyThrowable.class) {
            TypeManager.Activate("Android.Runtime.JavaProxyThrowable, Mono.Android", "", this, new Object[0]);
        }
    }

    public JavaProxyThrowable(String str, Throwable th) {
        super(str, th);
        if (getClass() == JavaProxyThrowable.class) {
            TypeManager.Activate("Android.Runtime.JavaProxyThrowable, Mono.Android", "System.String, System.Runtime:Java.Lang.Throwable, Mono.Android", this, new Object[]{str, th});
        }
    }

    public JavaProxyThrowable(String str) {
        super(str);
        if (getClass() == JavaProxyThrowable.class) {
            TypeManager.Activate("Android.Runtime.JavaProxyThrowable, Mono.Android", "System.String, System.Runtime", this, new Object[]{str});
        }
    }

    public JavaProxyThrowable(Throwable th) {
        super(th);
        if (getClass() == JavaProxyThrowable.class) {
            TypeManager.Activate("Android.Runtime.JavaProxyThrowable, Mono.Android", "Java.Lang.Throwable, Mono.Android", this, new Object[]{th});
        }
    }
}
