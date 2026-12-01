package mono.android.graphics;

import android.graphics.ImageDecoder;
import android.graphics.ImageDecoder$OnPartialImageListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class ImageDecoder_OnPartialImageListenerImplementor implements IGCUserPeer, ImageDecoder$OnPartialImageListener {
    public static final String __md_methods = "n_onPartialImage:(Landroid/graphics/ImageDecoder$DecodeException;)Z:GetOnPartialImage_Landroid_graphics_ImageDecoder_DecodeException_Handler:Android.Graphics.ImageDecoder+IOnPartialImageListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Graphics.ImageDecoder+IOnPartialImageListenerImplementor, Mono.Android", ImageDecoder_OnPartialImageListenerImplementor.class, __md_methods);
    }

    public ImageDecoder_OnPartialImageListenerImplementor() {
        if (getClass() == ImageDecoder_OnPartialImageListenerImplementor.class) {
            TypeManager.Activate("Android.Graphics.ImageDecoder+IOnPartialImageListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native boolean n_onPartialImage(ImageDecoder.DecodeException decodeException);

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

    public boolean onPartialImage(ImageDecoder.DecodeException decodeException) {
        return n_onPartialImage(decodeException);
    }
}
