package androidx.work;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class InputMergerFactory {
    public abstract InputMerger createInputMerger(String str);

    public final InputMerger createInputMergerWithDefaultFallback(String str) {
        str.getClass();
        InputMerger inputMergerCreateInputMerger = createInputMerger(str);
        if (inputMergerCreateInputMerger != null) {
            return inputMergerCreateInputMerger;
        }
        String str2 = InputMergerKt.a;
        try {
            Object objNewInstance = Class.forName(str).getDeclaredConstructor(null).newInstance(null);
            objNewInstance.getClass();
            return (InputMerger) objNewInstance;
        } catch (Exception e) {
            Logger.get().error(InputMergerKt.a, "Trouble instantiating ".concat(str), e);
            return null;
        }
    }
}
