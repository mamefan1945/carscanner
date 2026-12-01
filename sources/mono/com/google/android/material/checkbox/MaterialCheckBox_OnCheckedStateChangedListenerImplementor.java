package mono.com.google.android.material.checkbox;

import com.google.android.material.checkbox.MaterialCheckBox;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class MaterialCheckBox_OnCheckedStateChangedListenerImplementor implements IGCUserPeer, MaterialCheckBox.OnCheckedStateChangedListener {
    public static final String __md_methods = "n_onCheckedStateChangedListener:(Lcom/google/android/material/checkbox/MaterialCheckBox;I)V:GetOnCheckedStateChangedListener_Lcom_google_android_material_checkbox_MaterialCheckBox_IHandler:Google.Android.Material.CheckBox.MaterialCheckBox+IOnCheckedStateChangedListenerInvoker, Xamarin.Google.Android.Material\n";
    private ArrayList refList;

    static {
        Runtime.register("Google.Android.Material.CheckBox.MaterialCheckBox+IOnCheckedStateChangedListenerImplementor, Xamarin.Google.Android.Material", MaterialCheckBox_OnCheckedStateChangedListenerImplementor.class, __md_methods);
    }

    public MaterialCheckBox_OnCheckedStateChangedListenerImplementor() {
        if (getClass() == MaterialCheckBox_OnCheckedStateChangedListenerImplementor.class) {
            TypeManager.Activate("Google.Android.Material.CheckBox.MaterialCheckBox+IOnCheckedStateChangedListenerImplementor, Xamarin.Google.Android.Material", "", this, new Object[0]);
        }
    }

    private native void n_onCheckedStateChangedListener(MaterialCheckBox materialCheckBox, int i);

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

    @Override // com.google.android.material.checkbox.MaterialCheckBox.OnCheckedStateChangedListener
    public void onCheckedStateChangedListener(MaterialCheckBox materialCheckBox, int i) {
        n_onCheckedStateChangedListener(materialCheckBox, i);
    }
}
