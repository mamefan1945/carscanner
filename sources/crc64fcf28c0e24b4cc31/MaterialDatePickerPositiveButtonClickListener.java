package crc64fcf28c0e24b4cc31;

import com.google.android.material.datepicker.MaterialPickerOnPositiveButtonClickListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class MaterialDatePickerPositiveButtonClickListener implements IGCUserPeer, MaterialPickerOnPositiveButtonClickListener {
    public static final String __md_methods = "n_onPositiveButtonClick:(Ljava/lang/Object;)V:GetOnPositiveButtonClick_Ljava_lang_Object_Handler:Google.Android.Material.DatePicker.IMaterialPickerOnPositiveButtonClickListenerInvoker, Xamarin.Google.Android.Material\n";
    private ArrayList refList;

    static {
        Runtime.register("Microsoft.Maui.Handlers.MaterialDatePickerPositiveButtonClickListener, Microsoft.Maui", MaterialDatePickerPositiveButtonClickListener.class, __md_methods);
    }

    public MaterialDatePickerPositiveButtonClickListener() {
        if (getClass() == MaterialDatePickerPositiveButtonClickListener.class) {
            TypeManager.Activate("Microsoft.Maui.Handlers.MaterialDatePickerPositiveButtonClickListener, Microsoft.Maui", "", this, new Object[0]);
        }
    }

    private native void n_onPositiveButtonClick(Object obj);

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

    @Override // com.google.android.material.datepicker.MaterialPickerOnPositiveButtonClickListener
    public void onPositiveButtonClick(Object obj) {
        n_onPositiveButtonClick(obj);
    }
}
