package mono.android.media.session;

import android.media.session.MediaSessionManager$OnSession2TokensChangedListener;
import java.util.ArrayList;
import java.util.List;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class MediaSessionManager_OnSession2TokensChangedListenerImplementor implements IGCUserPeer, MediaSessionManager$OnSession2TokensChangedListener {
    public static final String __md_methods = "n_onSession2TokensChanged:(Ljava/util/List;)V:GetOnSession2TokensChanged_Ljava_util_List_Handler:Android.Media.Session.MediaSessionManager+IOnSession2TokensChangedListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Media.Session.MediaSessionManager+IOnSession2TokensChangedListenerImplementor, Mono.Android", MediaSessionManager_OnSession2TokensChangedListenerImplementor.class, __md_methods);
    }

    public MediaSessionManager_OnSession2TokensChangedListenerImplementor() {
        if (getClass() == MediaSessionManager_OnSession2TokensChangedListenerImplementor.class) {
            TypeManager.Activate("Android.Media.Session.MediaSessionManager+IOnSession2TokensChangedListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onSession2TokensChanged(List list);

    @Override // mono.android.IGCUserPeer
    public void monodroidAddReference(Object obj) {
        ArrayList arrayList = this.refList;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.refList = arrayList;
        }
        arrayList.add(obj);
    }

    @Override // mono.android.IGCUserPeer
    public void monodroidClearReferences() {
        ArrayList arrayList = this.refList;
        if (arrayList != null) {
            arrayList.clear();
        }
    }

    public void onSession2TokensChanged(List list) {
        n_onSession2TokensChanged(list);
    }
}
