package defpackage;

import androidx.navigation.NavType;
import java.lang.reflect.InvocationTargetException;
import java.util.List;
import java.util.Map;
import kotlin.coroutines.CoroutineContext;
import kotlin.jvm.functions.Function1;
import kotlinx.serialization.KSerializer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class dh implements hf0 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;
    public final /* synthetic */ Object c;

    public /* synthetic */ dh(Object obj, Object obj2, byte b) {
        this.a = b;
        this.b = obj;
        this.c = obj2;
    }

    @Override // defpackage.hf0
    public final Object c(Object obj, Object obj2, Object obj3) throws IllegalAccessException, InvocationTargetException {
        byte b = this.a;
        Object obj4 = this.c;
        Object obj5 = this.b;
        switch (b) {
            case 0:
                ah2.b((Function1) obj5, obj4, (CoroutineContext) obj3);
                return w82.INSTANCE;
            case 1:
                m21 m21Var = (m21) obj5;
                l21 l21Var = (l21) obj4;
                m21.i.set(m21Var, l21Var.owner);
                m21Var.c(l21Var.owner);
                return w82.INSTANCE;
            default:
                vn vnVar = (vn) obj4;
                int iIntValue = ((Integer) obj).intValue();
                String str = (String) obj2;
                NavType navType = (NavType) obj3;
                str.getClass();
                navType.getClass();
                Object obj6 = ((Map) obj5).get(str);
                obj6.getClass();
                List<String> list = (List) obj6;
                int i = an1.$EnumSwitchMapping$0[(((navType instanceof wf) || ((KSerializer) vnVar.d).getDescriptor().isElementOptional(iIntValue)) ? zm1.QUERY : zm1.PATH).ordinal()];
                if (i != 1) {
                    if (i != 2) {
                        throw new tp();
                    }
                    for (String str2 : list) {
                        vnVar.e = ((String) vnVar.e) + (((String) vnVar.e).length() == 0 ? "?" : "&") + str + '=' + str2;
                    }
                } else {
                    if (list.size() != 1) {
                        StringBuilder sbV = b2.v("Expected one value for argument ", str, ", found ");
                        sbV.append(list.size());
                        sbV.append("values instead.");
                        throw new IllegalArgumentException(sbV.toString().toString());
                    }
                    vnVar.c = ((String) vnVar.c) + '/' + ((String) uo.G(list));
                }
                return w82.INSTANCE;
        }
    }
}
