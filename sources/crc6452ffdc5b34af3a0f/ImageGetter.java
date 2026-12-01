package crc6452ffdc5b34af3a0f;

import android.graphics.drawable.Drawable;
import android.text.Html;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ImageGetter implements IGCUserPeer, Html.ImageGetter {
    public static final String __md_methods = "n_getDrawable:(Ljava/lang/String;)Landroid/graphics/drawable/Drawable;:GetGetDrawable_Ljava_lang_String_Handler:Android.Text.Html+IImageGetterInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Microsoft.Maui.Platform.ImageGetter, Microsoft.Maui", ImageGetter.class, __md_methods);
    }

    public ImageGetter() {
        if (getClass() == ImageGetter.class) {
            TypeManager.Activate("Microsoft.Maui.Platform.ImageGetter, Microsoft.Maui", "", this, new Object[0]);
        }
    }

    private native Drawable n_getDrawable(String str);

    @Override // android.text.Html.ImageGetter
    public Drawable getDrawable(String str) {
        return n_getDrawable(str);
    }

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
}
