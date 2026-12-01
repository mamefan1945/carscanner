package mono.android.media.effect;

import android.media.effect.Effect;
import android.media.effect.EffectUpdateListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class EffectUpdateListenerImplementor implements IGCUserPeer, EffectUpdateListener {
    public static final String __md_methods = "n_onEffectUpdated:(Landroid/media/effect/Effect;Ljava/lang/Object;)V:GetOnEffectUpdated_Landroid_media_effect_Effect_Ljava_lang_Object_Handler:Android.Media.Effect.IEffectUpdateListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Media.Effect.IEffectUpdateListenerImplementor, Mono.Android", EffectUpdateListenerImplementor.class, __md_methods);
    }

    public EffectUpdateListenerImplementor() {
        if (getClass() == EffectUpdateListenerImplementor.class) {
            TypeManager.Activate("Android.Media.Effect.IEffectUpdateListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onEffectUpdated(Effect effect, Object obj);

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

    @Override // android.media.effect.EffectUpdateListener
    public void onEffectUpdated(Effect effect, Object obj) {
        n_onEffectUpdated(effect, obj);
    }
}
