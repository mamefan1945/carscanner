package defpackage;

import android.os.Bundle;
import android.os.IBinder;
import android.util.Log;
import androidx.appcompat.view.menu.MenuBuilder;
import androidx.appcompat.view.menu.MenuItemImpl;
import androidx.appcompat.view.menu.b;
import androidx.core.util.Pair;
import androidx.media.MediaBrowserServiceCompat;
import androidx.media.e;
import androidx.media.h;
import java.util.HashMap;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class nk implements Runnable {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;
    public final /* synthetic */ Object c;
    public final /* synthetic */ Object d;
    public final /* synthetic */ Object e;

    public /* synthetic */ nk(Object obj, Object obj2, Object obj3, Object obj4, byte b) {
        this.a = b;
        this.e = obj;
        this.b = obj2;
        this.c = obj3;
        this.d = obj4;
    }

    @Override // java.lang.Runnable
    public final void run() {
        boolean z;
        byte b = this.a;
        boolean z2 = false;
        Object obj = this.d;
        Object obj2 = this.e;
        Object obj3 = this.b;
        Object obj4 = this.c;
        switch (b) {
            case 0:
                b bVar = (b) ((gv0) obj2).b;
                MenuItemImpl menuItemImpl = (MenuItemImpl) obj4;
                ok okVar = (ok) obj3;
                if (okVar != null) {
                    bVar.z = true;
                    okVar.menu.close(false);
                    bVar.z = false;
                }
                if (menuItemImpl.isEnabled() && menuItemImpl.hasSubMenu()) {
                    ((MenuBuilder) obj).performItemAction(menuItemImpl, 4);
                    return;
                }
                return;
            case 1:
                String str = (String) obj4;
                gv0 gv0Var = (gv0) obj2;
                h hVar = (h) ((MediaBrowserServiceCompat) gv0Var.b).e.get(((hy0) obj3).a.getBinder());
                if (hVar == null) {
                    Log.w("MBServiceCompat", "removeSubscription for callback that isn't registered id=" + str);
                    return;
                }
                MediaBrowserServiceCompat mediaBrowserServiceCompat = (MediaBrowserServiceCompat) gv0Var.b;
                IBinder iBinder = (IBinder) obj;
                HashMap<String, List<Pair<IBinder, Bundle>>> map = hVar.subscriptions;
                try {
                    if (iBinder == null) {
                        z = map.remove(str) != null;
                        mediaBrowserServiceCompat.f = hVar;
                        mediaBrowserServiceCompat.onUnsubscribe(str);
                        mediaBrowserServiceCompat.f = null;
                    } else {
                        List<Pair<IBinder, Bundle>> list = map.get(str);
                        if (list != null) {
                            Iterator<Pair<IBinder, Bundle>> it = list.iterator();
                            while (it.hasNext()) {
                                if (iBinder == it.next().first) {
                                    it.remove();
                                    z2 = true;
                                }
                            }
                            if (list.size() == 0) {
                                hVar.subscriptions.remove(str);
                            }
                        }
                        mediaBrowserServiceCompat.f = hVar;
                        mediaBrowserServiceCompat.onUnsubscribe(str);
                        mediaBrowserServiceCompat.f = null;
                        z = z2;
                    }
                    if (z) {
                        return;
                    }
                    Log.w("MBServiceCompat", "removeSubscription called for " + str + " which is not subscribed");
                    return;
                } catch (Throwable th) {
                    mediaBrowserServiceCompat.f = hVar;
                    mediaBrowserServiceCompat.onUnsubscribe(str);
                    mediaBrowserServiceCompat.f = null;
                    throw th;
                }
            default:
                String str2 = (String) obj4;
                gv0 gv0Var2 = (gv0) obj2;
                h hVar2 = (h) ((MediaBrowserServiceCompat) gv0Var2.b).e.get(((hy0) obj3).a.getBinder());
                if (hVar2 == null) {
                    Log.w("MBServiceCompat", "getMediaItem for callback that isn't registered id=" + str2);
                    return;
                }
                MediaBrowserServiceCompat mediaBrowserServiceCompat2 = (MediaBrowserServiceCompat) gv0Var2.b;
                e eVar = new e(str2, (vl1) obj);
                mediaBrowserServiceCompat2.f = hVar2;
                mediaBrowserServiceCompat2.onLoadItem(str2, eVar);
                mediaBrowserServiceCompat2.f = null;
                if (eVar.a()) {
                    return;
                }
                my1.k(b2.p("onLoadItem must call detach() or sendResult() before returning for id=", str2));
                return;
        }
    }
}
