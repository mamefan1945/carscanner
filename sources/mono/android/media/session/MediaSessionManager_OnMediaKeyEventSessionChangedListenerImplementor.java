package mono.android.media.session;

import android.media.session.MediaSession;
import android.media.session.MediaSessionManager$OnMediaKeyEventSessionChangedListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class MediaSessionManager_OnMediaKeyEventSessionChangedListenerImplementor implements IGCUserPeer, MediaSessionManager$OnMediaKeyEventSessionChangedListener {
    public static final String __md_methods = "n_onMediaKeyEventSessionChanged:(Ljava/lang/String;Landroid/media/session/MediaSession$Token;)V:GetOnMediaKeyEventSessionChanged_Ljava_lang_String_Landroid_media_session_MediaSession_Token_Handler:Android.Media.Session.MediaSessionManager+IOnMediaKeyEventSessionChangedListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Media.Session.MediaSessionManager+IOnMediaKeyEventSessionChangedListenerImplementor, Mono.Android", MediaSessionManager_OnMediaKeyEventSessionChangedListenerImplementor.class, __md_methods);
    }

    public MediaSessionManager_OnMediaKeyEventSessionChangedListenerImplementor() {
        if (getClass() == MediaSessionManager_OnMediaKeyEventSessionChangedListenerImplementor.class) {
            TypeManager.Activate("Android.Media.Session.MediaSessionManager+IOnMediaKeyEventSessionChangedListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onMediaKeyEventSessionChanged(String str, MediaSession.Token token);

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

    public void onMediaKeyEventSessionChanged(String str, MediaSession.Token token) {
        n_onMediaKeyEventSessionChanged(str, token);
    }
}
