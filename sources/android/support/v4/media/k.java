package android.support.v4.media;

import android.content.ComponentName;
import android.content.Context;
import android.media.browse.MediaBrowser;
import android.os.Binder;
import android.os.Bundle;
import android.os.Messenger;
import android.os.Process;
import android.os.RemoteException;
import android.support.v4.media.session.MediaSessionCompat;
import android.util.Log;
import androidx.media.MediaBrowserCompatUtils;
import androidx.media.MediaBrowserProtocol;
import defpackage.ib;
import java.lang.ref.WeakReference;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class k implements c, n, MediaBrowserCompat.ConnectionCallback.ConnectionCallbackInternal {
    public final Context a;
    public MediaSessionCompat.Token c;
    public Bundle d;
    protected final MediaBrowser mBrowserFwk;
    protected Messenger mCallbacksMessenger;
    protected final Bundle mRootHints;
    protected MediaBrowserCompat.ServiceBinderWrapper mServiceBinderWrapper;
    protected int mServiceVersion;
    protected final MediaBrowserCompat.CallbackHandler mHandler = new MediaBrowserCompat.CallbackHandler(this);
    public final ib b = new ib(0);

    public k(Context context, ComponentName componentName, MediaBrowserCompat.ConnectionCallback connectionCallback, Bundle bundle) {
        this.a = context;
        Bundle bundle2 = bundle != null ? new Bundle(bundle) : new Bundle();
        this.mRootHints = bundle2;
        bundle2.putInt(MediaBrowserProtocol.EXTRA_CLIENT_VERSION, 1);
        bundle2.putInt(MediaBrowserProtocol.EXTRA_CALLING_PID, Process.myPid());
        connectionCallback.b = this;
        this.mBrowserFwk = new MediaBrowser(context, componentName, connectionCallback.a, bundle2);
    }

    @Override // android.support.v4.media.c
    public void a(String str, Bundle bundle, MediaBrowserCompat.SubscriptionCallback subscriptionCallback) {
        ib ibVar = this.b;
        p pVar = (p) ibVar.get(str);
        if (pVar == null) {
            pVar = new p();
            ibVar.put(str, pVar);
        }
        subscriptionCallback.c = new WeakReference(pVar);
        Bundle bundle2 = bundle == null ? null : new Bundle(bundle);
        ArrayList arrayList = pVar.a;
        ArrayList arrayList2 = pVar.b;
        int i = 0;
        while (true) {
            if (i >= arrayList2.size()) {
                arrayList.add(subscriptionCallback);
                arrayList2.add(bundle2);
                break;
            } else {
                if (MediaBrowserCompatUtils.areSameOptions((Bundle) arrayList2.get(i), bundle2)) {
                    arrayList.set(i, subscriptionCallback);
                    break;
                }
                i++;
            }
        }
        MediaBrowserCompat.ServiceBinderWrapper serviceBinderWrapper = this.mServiceBinderWrapper;
        if (serviceBinderWrapper == null) {
            this.mBrowserFwk.subscribe(str, subscriptionCallback.a);
            return;
        }
        try {
            Binder binder = subscriptionCallback.b;
            Messenger messenger = this.mCallbacksMessenger;
            Bundle bundle3 = new Bundle();
            bundle3.putString(MediaBrowserProtocol.DATA_MEDIA_ITEM_ID, str);
            bundle3.putBinder(MediaBrowserProtocol.DATA_CALLBACK_TOKEN, binder);
            bundle3.putBundle(MediaBrowserProtocol.DATA_OPTIONS, bundle2);
            serviceBinderWrapper.a(3, bundle3, messenger);
        } catch (RemoteException unused) {
            Log.i("MediaBrowserCompat", "Remote error subscribing media item: " + str);
        }
    }

    @Override // android.support.v4.media.c
    public void b(String str, MediaBrowserCompat.SubscriptionCallback subscriptionCallback) {
        ib ibVar = this.b;
        p pVar = (p) ibVar.get(str);
        if (pVar == null) {
            return;
        }
        ArrayList arrayList = pVar.b;
        ArrayList arrayList2 = pVar.a;
        MediaBrowserCompat.ServiceBinderWrapper serviceBinderWrapper = this.mServiceBinderWrapper;
        if (serviceBinderWrapper != null) {
            try {
                if (subscriptionCallback == null) {
                    Messenger messenger = this.mCallbacksMessenger;
                    Bundle bundle = new Bundle();
                    bundle.putString(MediaBrowserProtocol.DATA_MEDIA_ITEM_ID, str);
                    bundle.putBinder(MediaBrowserProtocol.DATA_CALLBACK_TOKEN, null);
                    serviceBinderWrapper.a(4, bundle, messenger);
                } else {
                    for (int size = arrayList2.size() - 1; size >= 0; size--) {
                        if (arrayList2.get(size) == subscriptionCallback) {
                            MediaBrowserCompat.ServiceBinderWrapper serviceBinderWrapper2 = this.mServiceBinderWrapper;
                            Binder binder = subscriptionCallback.b;
                            Messenger messenger2 = this.mCallbacksMessenger;
                            serviceBinderWrapper2.getClass();
                            Bundle bundle2 = new Bundle();
                            bundle2.putString(MediaBrowserProtocol.DATA_MEDIA_ITEM_ID, str);
                            bundle2.putBinder(MediaBrowserProtocol.DATA_CALLBACK_TOKEN, binder);
                            serviceBinderWrapper2.a(4, bundle2, messenger2);
                            arrayList2.remove(size);
                            arrayList.remove(size);
                        }
                    }
                }
            } catch (RemoteException unused) {
                Log.d("MediaBrowserCompat", "removeSubscription failed with RemoteException parentId=" + str);
            }
        } else if (subscriptionCallback == null) {
            this.mBrowserFwk.unsubscribe(str);
        } else {
            for (int size2 = arrayList2.size() - 1; size2 >= 0; size2--) {
                if (arrayList2.get(size2) == subscriptionCallback) {
                    arrayList2.remove(size2);
                    arrayList.remove(size2);
                }
            }
            if (arrayList2.size() == 0) {
                this.mBrowserFwk.unsubscribe(str);
            }
        }
        if (arrayList2.isEmpty() || subscriptionCallback == null) {
            ibVar.remove(str);
        }
    }

    public final void c(Messenger messenger, String str, ArrayList arrayList, Bundle bundle, Bundle bundle2) {
        MediaBrowserCompat.SubscriptionCallback subscriptionCallback;
        if (this.mCallbacksMessenger != messenger) {
            return;
        }
        p pVar = (p) this.b.get(str);
        if (pVar == null) {
            if (MediaBrowserCompat.b) {
                Log.d("MediaBrowserCompat", "onLoadChildren for id that isn't subscribed id=" + str);
                return;
            }
            return;
        }
        ArrayList arrayList2 = pVar.b;
        int i = 0;
        while (true) {
            if (i >= arrayList2.size()) {
                subscriptionCallback = null;
                break;
            } else {
                if (MediaBrowserCompatUtils.areSameOptions((Bundle) arrayList2.get(i), bundle)) {
                    subscriptionCallback = (MediaBrowserCompat.SubscriptionCallback) pVar.a.get(i);
                    break;
                }
                i++;
            }
        }
        if (subscriptionCallback != null) {
            if (bundle == null) {
                if (arrayList == null) {
                    subscriptionCallback.onError(str);
                    return;
                }
                this.d = bundle2;
                subscriptionCallback.onChildrenLoaded(str, arrayList);
                this.d = null;
                return;
            }
            if (arrayList == null) {
                subscriptionCallback.onError(str, bundle);
                return;
            }
            this.d = bundle2;
            subscriptionCallback.onChildrenLoaded(str, arrayList, bundle);
            this.d = null;
        }
    }
}
