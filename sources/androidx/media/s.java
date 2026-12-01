package androidx.media;

import android.os.Bundle;
import android.os.IBinder;
import android.os.RemoteException;
import android.support.v4.media.session.MediaSessionCompat;
import android.util.Log;
import defpackage.b2;
import defpackage.gv0;
import defpackage.hy0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class s implements Runnable {
    public final /* synthetic */ hy0 a;
    public final /* synthetic */ String b;
    public final /* synthetic */ int c;
    public final /* synthetic */ int d;
    public final /* synthetic */ Bundle e;
    public final /* synthetic */ gv0 f;

    public s(int i, int i2, gv0 gv0Var, hy0 hy0Var, Bundle bundle, String str) {
        this.f = gv0Var;
        this.a = hy0Var;
        this.b = str;
        this.c = i;
        this.d = i2;
        this.e = bundle;
    }

    /* JADX WARN: Type inference fix 'apply assigned field type' failed
    java.lang.UnsupportedOperationException: ArgType.getObject(), call class: class jadx.core.dex.instructions.args.ArgType$UnknownArg
    	at jadx.core.dex.instructions.args.ArgType.getObject(ArgType.java:596)
    	at jadx.core.dex.attributes.nodes.ClassTypeVarsAttr.getTypeVarsMapFor(ClassTypeVarsAttr.java:35)
    	at jadx.core.dex.nodes.utils.TypeUtils.replaceClassGenerics(TypeUtils.java:177)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.insertExplicitUseCast(FixTypesVisitor.java:397)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.tryFieldTypeWithNewCasts(FixTypesVisitor.java:359)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.applyFieldType(FixTypesVisitor.java:309)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.visit(FixTypesVisitor.java:94)
     */
    @Override // java.lang.Runnable
    public final void run() {
        hy0 hy0Var = this.a;
        IBinder binder = hy0Var.a.getBinder();
        gv0 gv0Var = this.f;
        ((MediaBrowserServiceCompat) gv0Var.b).e.remove(binder);
        MediaBrowserServiceCompat mediaBrowserServiceCompat = (MediaBrowserServiceCompat) gv0Var.b;
        int i = this.d;
        Bundle bundle = this.e;
        String str = this.b;
        h hVar = new h(mediaBrowserServiceCompat, str, this.c, i, bundle, hy0Var);
        mediaBrowserServiceCompat.f = hVar;
        MediaBrowserServiceCompat.BrowserRoot browserRootOnGetRoot = mediaBrowserServiceCompat.onGetRoot(str, this.d, this.e);
        hVar.root = browserRootOnGetRoot;
        mediaBrowserServiceCompat.f = null;
        if (browserRootOnGetRoot == null) {
            StringBuilder sbV = b2.v("No root for client ", str, " from service ");
            sbV.append(s.class.getName());
            Log.i("MBServiceCompat", sbV.toString());
            try {
                hy0Var.b(2, null);
                return;
            } catch (RemoteException unused) {
                Log.w("MBServiceCompat", "Calling onConnectFailed() failed. Ignoring. pkg=".concat(str));
                return;
            }
        }
        try {
            mediaBrowserServiceCompat.e.put(binder, hVar);
            binder.linkToDeath(hVar, 0);
            if (mediaBrowserServiceCompat.h != null) {
                String rootId = hVar.root.getRootId();
                MediaSessionCompat.Token token = mediaBrowserServiceCompat.h;
                Bundle extras = hVar.root.getExtras();
                if (extras == null) {
                    extras = new Bundle();
                }
                extras.putInt(MediaBrowserProtocol.EXTRA_SERVICE_VERSION, 2);
                Bundle bundle2 = new Bundle();
                bundle2.putString(MediaBrowserProtocol.DATA_MEDIA_ITEM_ID, rootId);
                bundle2.putParcelable(MediaBrowserProtocol.DATA_MEDIA_SESSION_TOKEN, token);
                bundle2.putBundle(MediaBrowserProtocol.DATA_ROOT_HINTS, extras);
                hy0Var.b(1, bundle2);
            }
        } catch (RemoteException unused2) {
            Log.w("MBServiceCompat", "Calling onConnect() failed. Dropping client. pkg=".concat(str));
            mediaBrowserServiceCompat.e.remove(binder);
        }
    }
}
